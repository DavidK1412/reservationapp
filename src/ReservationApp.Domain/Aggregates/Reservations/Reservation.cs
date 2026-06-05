using ReservationApp.Domain.Exceptions;

namespace ReservationApp.Domain.Aggregates.Reservations;

public sealed class Reservation
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string Origin { get; private set; } = string.Empty;
    public string Destination { get; private set; } = string.Empty;
    public DateTime Date { get; private set; }
    public int Passengers { get; private set; }
    public ServiceType ServiceType { get; private set; }
    public ReservationStatus Status { get; private set; }
    public decimal PriceCop { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Reservation()
    {
    }

    public static Reservation Create(
        string customerName,
        string origin,
        string destination,
        DateTime date,
        int passengers,
        ServiceType serviceType,
        decimal priceCop,
        DateTime createdAtUtc)
    {
        ValidateRequiredFields(customerName, origin, destination);
        ValidatePassengers(passengers);
        ValidateRoute(origin, destination);

        return new Reservation
        {
            Id = Guid.NewGuid(),
            CustomerName = customerName.Trim(),
            Origin = origin.Trim(),
            Destination = destination.Trim(),
            Date = date,
            Passengers = passengers,
            ServiceType = serviceType,
            Status = ReservationStatus.Created,
            PriceCop = priceCop,
            CreatedAt = createdAtUtc
        };
    }

    public void Confirm()
    {
        if (Status == ReservationStatus.Cancelled)
            throw new InvalidReservationStateException("No se puede confirmar una reserva cancelada.");

        if (Status == ReservationStatus.Confirmed)
            throw new InvalidReservationStateException("La reserva ya está confirmada.");

        Status = ReservationStatus.Confirmed;
    }

    public void Cancel()
    {
        if (Status == ReservationStatus.Cancelled)
            throw new InvalidReservationStateException("La reserva ya está cancelada.");

        Status = ReservationStatus.Cancelled;
    }

    public bool HasSameBusinessKeyAs(Reservation other)
    {
        return Normalize(CustomerName) == Normalize(other.CustomerName)
               && Normalize(Origin) == Normalize(other.Origin)
               && Normalize(Destination) == Normalize(other.Destination)
               && TruncateToMinute(Date) == TruncateToMinute(other.Date)
               && ServiceType == other.ServiceType;
    }

    private static void ValidateRequiredFields(string customerName, string origin, string destination)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ValidationException("El nombre del cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(origin))
            throw new ValidationException("El origen es obligatorio.");

        if (string.IsNullOrWhiteSpace(destination))
            throw new ValidationException("El destino es obligatorio.");
    }

    private static void ValidatePassengers(int passengers)
    {
        if (passengers is < 1 or > 6)
            throw new ValidationException("El número de pasajeros debe estar entre 1 y 6.");
    }

    private static void ValidateRoute(string origin, string destination)
    {
        if (Normalize(origin) == Normalize(destination))
            throw new ValidationException("El origen y el destino deben ser distintos.");
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();

    private static DateTime TruncateToMinute(DateTime value) =>
        new(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0, value.Kind);
}
