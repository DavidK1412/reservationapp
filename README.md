# ReservationApp

API REST en .NET 8 para gestionar reservas de traslados. Implementada con **DDD** y **Clean Architecture**, persistencia con **EF Core InMemory** y cobertura de tests superior al 80%.

---

## 2.1 Contexto de la solución y contratos

### Contexto

Servicio backend para una plataforma de reservas de traslados. El cliente crea reservas, consulta su estado y las confirma o cancela. El precio se calcula automáticamente según reglas de negocio.

### Endpoints

| Método | Ruta | Descripción | Éxito |
|--------|------|-------------|-------|
| `POST` | `/reservations` | Crear reserva | `201 Created` |
| `GET` | `/reservations` | Listar todas | `200 OK` |
| `GET` | `/reservations/{id}` | Obtener por ID | `200 OK` |
| `PATCH` | `/reservations/{id}/confirm` | Confirmar | `200 OK` |
| `PATCH` | `/reservations/{id}/cancel` | Cancelar | `200 OK` |

### Idempotencia (generada en backend)

El backend genera automáticamente una llave a partir del contenido del `POST` (hash SHA-256 de cliente, ruta, fecha, pasajeros y tipo de servicio). El cliente **no envía ningún header**.

**Escenario típico:** el cliente reintenta el mismo `POST` tras un timeout. El backend calcula la misma llave, detecta que ya procesó esa petición y responde `409`.

| | Duplicado de negocio | Idempotencia (backend) |
|---|---|---|
| **¿Qué detecta?** | Misma reserva según regla de negocio (sin considerar pasajeros) | Mismo payload completo reenviado |
| **¿Quién genera la clave?** | Regla en el agregado | `IdempotencyKeyGenerator` en Application |
| **Acción** | `409 Conflict` | `409 Conflict` |

### Request — crear reserva

```http
POST /reservations
Content-Type: application/json
```

```json
{
  "customerName": "Juan Pérez",
  "origin": "Bogotá",
  "destination": "Aeropuerto El Dorado",
  "date": "2026-12-20T10:00:00",
  "passengers": 3,
  "serviceType": "standard"
}
```

| Campo | Tipo | Reglas |
|-------|------|--------|
| `customerName` | string | Obligatorio |
| `origin` | string | Obligatorio, distinto de `destination` |
| `destination` | string | Obligatorio |
| `date` | datetime | Válida, no en el pasado |
| `passengers` | int | Entre 1 y 6 |
| `serviceType` | string | `"standard"` o `"premium"` |

### Response — reserva

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "customerName": "Juan Pérez",
  "origin": "Bogotá",
  "destination": "Aeropuerto El Dorado",
  "date": "2026-12-20T10:00:00",
  "passengers": 3,
  "serviceType": "standard",
  "status": "created",
  "priceCop": 66500,
  "createdAt": "2026-06-05T17:30:00Z"
}
```

### Estados

| Estado | Valor | Transiciones permitidas |
|--------|-------|-------------------------|
| Creada | `created` | → `confirmed`, → `cancelled` |
| Confirmada | `confirmed` | → `cancelled` |
| Cancelada | `cancelled` | (final) |

### Reglas de precio (COP)

1. Base: **Standard** 50.000 | **Premium** 80.000
2. + 10.000 por pasajero
3. Multiplicadores en cadena sobre el subtotal:
   - × 1.20 si es el mismo día
   - × 1.15 si hay más de 4 pasajeros
   - × 1.10 si es premium y hay más de 3 pasajeros
   - × 0.95 si la reserva es con 2+ días de anticipación

**Fórmula:**

```
subtotal = base + (pasajeros × 10.000)
precio   = redondear(subtotal × multiplicadores aplicables)
```

Los multiplicadores se aplican en el orden listado arriba, uno tras otro.

### Ejemplos de pricing

> Referencia para los ejemplos: hoy = `2026-04-18`

| # | Escenario | Cálculo | Total |
|---|-----------|---------|-------|
| 1 | Standard, 3 pax, mañana (+1 día) | `50.000 + (3 × 10.000)` | **80.000** |
| 2 | Standard, 3 pax, mismo día | `80.000 × 1.20` | **96.000** |
| 3 | Standard, 2 pax, +2 días anticipación | `(50.000 + 20.000) × 0.95` | **66.500** |
| 4 | Standard, 5 pax, mañana | `(50.000 + 50.000) × 1.15` | **115.000** |
| 5 | Premium, 4 pax, mañana | `(80.000 + 40.000) × 1.10` | **132.000** |
| 6 | Premium, 5 pax, mismo día (todos los recargos) | ver desglose abajo | **197.340** |

**Desglose ejemplo 6** — Premium, 5 pasajeros, mismo día:

```
Paso 1 — Base + pasajeros:     80.000 + (5 × 10.000) = 130.000
Paso 2 — Mismo día (×1.20):    130.000 × 1.20        = 156.000
Paso 3 — Más de 4 pax (×1.15): 156.000 × 1.15        = 179.400
Paso 4 — Premium >3 pax (×1.10): 179.400 × 1.10      = 197.340
         (sin descuento anticipación: es el mismo día)
```

**Desglose ejemplo 3** — Standard, 2 pasajeros, reserva para el `2026-04-20`:

```
Paso 1 — Base + pasajeros:     50.000 + (2 × 10.000) =  70.000
Paso 2 — Anticipación ≥2 días (×0.95): 70.000 × 0.95  =  66.500
```

### Errores HTTP

| Código | Cuándo |
|--------|--------|
| `400` | Validación fallida (campos, pasajeros, fecha, origen = destino) |
| `404` | Reserva no encontrada |
| `409` | Duplicado de negocio, key de idempotencia ya usada, transición de estado inválida |

```json
{
  "title": "Duplicate reservation",
  "detail": "Ya existe una reserva idéntica para el mismo cliente, ruta, fecha y tipo de servicio.",
  "status": 409
}
```

---

## 2.2 Agregados y arquitectura

### Agregado principal: `Reservation`

Único agregado de dominio. Encapsula:

- Invariantes de creación (campos, pasajeros, origen ≠ destino)
- Transiciones de estado (`Confirm()`, `Cancel()`)
- Detección de duplicado de negocio (`HasSameBusinessKeyAs()`)

```
Reservation (Aggregate Root)
├── Id, CustomerName, Origin, Destination
├── Date, Passengers
├── ServiceType (enum), Status (enum)
├── PriceCop, CreatedAt
└── Confirm() / Cancel()
```

### Módulo transversal: Idempotencia

**Independiente del agregado `Reservation`.** No vive en el dominio de reservas; es un servicio de aplicación con su propia tabla.

| Concepto | Responsabilidad |
|----------|-----------------|
| `IIdempotencyService` | Contrato en Application |
| `IdempotencyService` | Implementación en Infrastructure |
| `idempotency_records` | Tabla propia (`key + operation`) |

**Flujo en `POST /reservations`:**

1. Generar llave con `IdempotencyKeyGenerator.FromCreateCommand(...)`
2. Si la llave ya existe → `409`
3. Ejecutar lógica de negocio y registrar la llave si fue exitoso

### Capas (Clean Architecture)

```
┌─────────────────────────────────────────────┐
│  ReservationApp.Api          (HTTP, Swagger) │
├─────────────────────────────────────────────┤
│  ReservationApp.Infrastructure (EF, repos)   │
├─────────────────────────────────────────────┤
│  ReservationApp.Application  (handlers)      │
├─────────────────────────────────────────────┤
│  ReservationApp.Domain       (reglas puras)   │
└─────────────────────────────────────────────┘
         Dependencias apuntan hacia adentro ↑
```

| Capa | Contenido clave |
|------|-----------------|
| **Domain** | `Reservation`, `PricingPolicy`, enums, excepciones |
| **Application** | Handlers, `IIdempotencyService`, validadores, DTOs |
| **Infrastructure** | `ReservationDbContext`, repositorios, `IdempotencyService` |
| **Api** | Endpoints, middleware de errores, DI |

### Modelo relacional

```
reservation                          idempotency_records
├── id (PK)                          ├── idempotency_key (PK)
├── customer_name                    ├── operation (PK)
├── origin                           └── created_at
├── destination
├── date
├── passengers
├── service_type (int)
├── status (int)
├── price_cop
└── created_at
```

Sin FK entre tablas: la idempotencia es un módulo autónomo.

### Estructura del repositorio

```
reservationapp/
├── ReservationApp.sln
├── postman/
│   ├── ReservationApp.postman_collection.json
│   └── ReservationApp.Local.postman_environment.json
├── specs/
├── src/
│   ├── ReservationApp.Domain/
│   ├── ReservationApp.Application/
│   ├── ReservationApp.Infrastructure/
│   └── ReservationApp.Api/          ← entry point
└── tests/
    ├── ReservationApp.Domain.UnitTests/
    ├── ReservationApp.Application.UnitTests/
    ├── ReservationApp.Idempotency.UnitTests/
    ├── ReservationApp.Infrastructure.UnitTests/
    └── ReservationApp.Api.IntegrationTests/
```

---

## 2.3 Setup del proyecto

### Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (Opcional) [Postman](https://www.postman.com/) para probar la API

### Clonar y ejecutar

```bash
git clone <url-del-repo>
cd reservationapp

dotnet restore ReservationApp.sln
dotnet run --project src/ReservationApp.Api
```

Swagger: [http://localhost:5170/swagger](http://localhost:5170/swagger)

### Tests

```bash
dotnet test ReservationApp.sln --collect:"XPlat Code Coverage"
```

Cobertura actual: **> 93%** líneas.

### Postman

1. Importa `postman/ReservationApp.postman_collection.json`
2. Importa `postman/ReservationApp.Local.postman_environment.json`
3. Selecciona el environment **ReservationApp - Local**
4. Ejecuta la carpeta **Flujo principal** con Collection Runner (en orden)
5. Luego **Errores al crear** para probar idempotencia, duplicados y validaciones

Las fechas se calculan automáticamente (+5 días). La idempotencia no requiere headers.
---

## 2.4 Posibles mejoras

### Negocio y experiencia del cliente

| Mejora | Descripción | Valor de negocio |
|--------|-------------|------------------|
| **Idempotencia con replay** | Ante un reintento con el mismo payload, devolver la reserva ya creada (`200/201` con el mismo body) en lugar de `409`. | El cliente no pierde la reserva por un timeout; menos llamadas a soporte y menos duplicados accidentales. |
| **Paginación y filtros** | `GET /reservations?status=created&serviceType=premium&from=2026-04-01&to=2026-04-30&page=1&pageSize=20` | Operadores y clientes corporativos pueden consultar volúmenes grandes sin cargar toda la lista. |
| **Pagos parciales (anticipo)** | Permitir abonar un porcentaje al crear (`depositCop`) y saldar el resto antes del viaje. Estados: `PendingPayment`, `PartiallyPaid`, `Paid`. | Asegura la reserva con un anticipo y reduce cancelaciones de último momento. |
| **Recordatorio de reservas sin confirmar** | Job programado (cron/worker) que detecta reservas en `created` próximas a la fecha (ej. 24–48 h antes) y dispara notificación (email/SMS/push). | Disminuye no-shows y da tiempo al equipo para confirmar disponibilidad del vehículo. |
| **Expiración automática** | Cancelar reservas `created` no confirmadas X horas antes del viaje si no hay pago o confirmación. | Libera cupo y evita bloquear flota por reservas fantasma. |
| **Tarifas dinámicas** | Ajustar precio por demanda, franja horaria o temporada (sobre `PricingPolicy`). | Maximizar ingresos en horas pico y mejorar ocupación en valle. |
| **Historial de cambios de estado** | Auditoría de quién confirmó/canceló y cuándo. | Trazabilidad operativa y resolución de disputas con el cliente. |

### Operación

| Mejora | Descripción | Valor de negocio |
|--------|-------------|------------------|
| **Ventana de gracia para cancelación** | Política de reembolso según anticipación (ej. 100% si cancela 48 h antes, 50% si cancela 12 h antes). | Reglas claras para el cliente y menor fricción comercial. |
| **Notificación al confirmar** | Enviar comprobante con precio final, origen/destino y código de reserva. | Mejora la confianza del usuario y reduce consultas repetidas. |

### Propuesta técnica alineada al negocio

```
┌─────────────┐     ┌──────────────────┐     ┌─────────────────┐
│  API REST   │────▶│  Casos de uso    │────▶│  Dominio        │
└─────────────┘     └──────────────────┘     └─────────────────┘
                            │
              ┌─────────────┼─────────────┐
              ▼             ▼             ▼
      ┌─────────────┐ ┌──────────┐ ┌──────────────┐
      │ Idempotency │ │ Payments │ │ Scheduler    │
      │ + replay    │ │ partial  │ │ (cron jobs)  │
      └─────────────┘ └──────────┘ └──────────────┘
```

**Idempotencia con replay (detalle):** guardar en `idempotency_records` el `response_body` serializado. En un reintento, devolver esa respuesta en lugar de `409`.

**Cron de recordatorios (detalle):** worker que ejecute cada hora, consulte reservas `created` con `date` entre `now + 24h` y `now + 48h`, y publique evento `ReservationReminderDue`.

**Pagos parciales (detalle):** nuevo agregado o entidad `Payment` vinculada a `Reservation`, con monto mínimo configurable (ej. 30% del `priceCop`).

### Mejoras técnicas complementarias

| Mejora | Beneficio |
|--------|-----------|
| Persistencia real (PostgreSQL/SQL Server) | Datos duraderos, índices únicos reales, reporting |
| Autenticación y roles | Separar cliente, operador y admin |
| Eventos de dominio (`ReservationConfirmed`, `PaymentReceived`) | Integrar pasarelas de pago y mensajería |
| CI/CD con umbral de cobertura | Mantener calidad al crecer el dominio |

---

## Supuestos documentados

1. Fechas validadas contra `DateTime.UtcNow`.
2. Multiplicadores de precio se aplican en cadena sobre el subtotal acumulado.
3. Duplicado de negocio normaliza strings (trim + case-insensitive) y fecha al minuto.
4. EF InMemory no garantiza índices únicos como una BD real; la validación de duplicados ocurre en Application.
5. La llave de idempotencia se genera en backend; no requiere headers del cliente.
