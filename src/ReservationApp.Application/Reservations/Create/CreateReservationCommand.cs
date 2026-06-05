using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.Reservations.Create;

public sealed record CreateReservationCommand(
    string CustomerName,
    string Origin,
    string Destination,
    DateTime Date,
    int Passengers,
    ServiceType ServiceType);
