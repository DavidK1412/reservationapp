namespace ReservationApp.Application.Reservations.Dtos;

public sealed record ReservationDto(
    Guid Id,
    string CustomerName,
    string Origin,
    string Destination,
    DateTime Date,
    int Passengers,
    string ServiceType,
    string Status,
    decimal PriceCop,
    DateTime CreatedAt);
