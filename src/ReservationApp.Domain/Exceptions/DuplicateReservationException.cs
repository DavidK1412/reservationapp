namespace ReservationApp.Domain.Exceptions;

public sealed class DuplicateReservationException()
    : DomainException("Ya existe una reserva idéntica para el mismo cliente, ruta, fecha y tipo de servicio.");
