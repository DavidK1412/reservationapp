using ReservationApp.Application.Reservations.Mappings;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.UnitTests.Mappings;

public sealed class ReservationMapperTests
{
    [Theory]
    [InlineData("standard", ServiceType.Standard)]
    [InlineData("PREMIUM", ServiceType.Premium)]
    public void ParseServiceType_ValidValues_ReturnsEnum(string input, ServiceType expected)
    {
        var result = ReservationMapper.ParseServiceType(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void ParseServiceType_InvalidValue_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => ReservationMapper.ParseServiceType("vip"));
    }

    [Fact]
    public void ToDto_MapsAllFields()
    {
        var reservation = Reservation.Create(
            "Juan Pérez",
            "Bogotá",
            "Medellín",
            new DateTime(2026, 5, 1, 10, 0, 0, DateTimeKind.Utc),
            2,
            ServiceType.Premium,
            120_000m,
            new DateTime(2026, 4, 1, 8, 0, 0, DateTimeKind.Utc));

        var dto = ReservationMapper.ToDto(reservation);

        Assert.Equal("premium", dto.ServiceType);
        Assert.Equal("created", dto.Status);
        Assert.Equal(120_000m, dto.PriceCop);
    }
}
