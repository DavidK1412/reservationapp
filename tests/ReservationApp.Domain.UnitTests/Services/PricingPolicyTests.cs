using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Domain.Services;

namespace ReservationApp.Domain.UnitTests.Services;

public sealed class PricingPolicyTests
{
    private readonly PricingPolicy _sut = new();
    private static readonly DateTime ReferenceDate = new(2026, 4, 18, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Calculate_StandardWithThreePassengers_ReturnsBasePlusPassengers()
    {
        var input = new PricingInput(
            ServiceType.Standard,
            Passengers: 3,
            ReservationDate: new DateTime(2026, 4, 19, 10, 0, 0, DateTimeKind.Utc),
            ReferenceDate);

        var result = _sut.Calculate(input);

        Assert.Equal(80_000m, result);
    }

    [Fact]
    public void Calculate_SameDay_AppliesTwentyPercentSurcharge()
    {
        var input = new PricingInput(
            ServiceType.Standard,
            Passengers: 3,
            ReservationDate: new DateTime(2026, 4, 18, 15, 0, 0, DateTimeKind.Utc),
            ReferenceDate);

        var result = _sut.Calculate(input);

        Assert.Equal(96_000m, result);
    }

    [Fact]
    public void Calculate_MoreThanFourPassengers_AppliesFifteenPercentSurcharge()
    {
        var input = new PricingInput(
            ServiceType.Standard,
            Passengers: 5,
            ReservationDate: new DateTime(2026, 4, 19, 10, 0, 0, DateTimeKind.Utc),
            ReferenceDate);

        var result = _sut.Calculate(input);

        Assert.Equal(115_000m, result);
    }

    [Fact]
    public void Calculate_PremiumWithFourPassengers_AppliesTenPercentAdditional()
    {
        var input = new PricingInput(
            ServiceType.Premium,
            Passengers: 4,
            ReservationDate: new DateTime(2026, 4, 19, 10, 0, 0, DateTimeKind.Utc),
            ReferenceDate);

        var result = _sut.Calculate(input);

        Assert.Equal(132_000m, result);
    }

    [Fact]
    public void Calculate_TwoDaysAdvance_AppliesFivePercentDiscount()
    {
        var input = new PricingInput(
            ServiceType.Standard,
            Passengers: 2,
            ReservationDate: new DateTime(2026, 4, 20, 10, 0, 0, DateTimeKind.Utc),
            ReferenceDate);

        var result = _sut.Calculate(input);

        Assert.Equal(66_500m, result);
    }

    [Fact]
    public void Calculate_PremiumSameDayWithFivePassengers_AppliesAllMultipliers()
    {
        var input = new PricingInput(
            ServiceType.Premium,
            Passengers: 5,
            ReservationDate: new DateTime(2026, 4, 18, 18, 0, 0, DateTimeKind.Utc),
            ReferenceDate);

        var result = _sut.Calculate(input);

        Assert.Equal(197_340m, result);
    }
}
