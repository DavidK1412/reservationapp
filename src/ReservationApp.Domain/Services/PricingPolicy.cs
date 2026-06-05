using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Domain.Services;

public sealed class PricingPolicy : IPricingPolicy
{
    private const decimal StandardBasePrice = 50_000m;
    private const decimal PremiumBasePrice = 80_000m;
    private const decimal PassengerSurcharge = 10_000m;

    public decimal Calculate(PricingInput input)
    {
        var basePrice = input.ServiceType == ServiceType.Standard
            ? StandardBasePrice
            : PremiumBasePrice;

        var subtotal = basePrice + (input.Passengers * PassengerSurcharge);

        if (IsSameDay(input.ReservationDate, input.ReferenceDate))
            subtotal *= 1.20m;

        if (input.Passengers > 4)
            subtotal *= 1.15m;

        if (input.ServiceType == ServiceType.Premium && input.Passengers > 3)
            subtotal *= 1.10m;

        if (GetAdvanceDays(input.ReservationDate, input.ReferenceDate) >= 2)
            subtotal *= 0.95m;

        return Math.Round(subtotal, 0, MidpointRounding.AwayFromZero);
    }

    private static bool IsSameDay(DateTime reservationDate, DateTime referenceDate) =>
        reservationDate.Date == referenceDate.Date;

    private static int GetAdvanceDays(DateTime reservationDate, DateTime referenceDate) =>
        (reservationDate.Date - referenceDate.Date).Days;
}
