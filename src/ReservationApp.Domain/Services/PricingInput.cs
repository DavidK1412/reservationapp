using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Domain.Services;

public sealed record PricingInput(
    ServiceType ServiceType,
    int Passengers,
    DateTime ReservationDate,
    DateTime ReferenceDate);
