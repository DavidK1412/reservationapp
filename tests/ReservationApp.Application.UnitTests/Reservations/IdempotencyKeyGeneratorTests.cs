using ReservationApp.Application.Reservations.Create;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.UnitTests.Reservations;

public sealed class IdempotencyKeyGeneratorTests
{
    [Fact]
    public void FromCreateCommand_SamePayload_ProducesSameKey()
    {
        var command = BuildCommand();
        var equivalent = command with
        {
            CustomerName = "  juan pérez ",
            Origin = "BOGOTÁ"
        };

        var first = IdempotencyKeyGenerator.FromCreateCommand(command);
        var second = IdempotencyKeyGenerator.FromCreateCommand(equivalent);

        Assert.Equal(first, second);
    }

    [Fact]
    public void FromCreateCommand_DifferentPassengers_ProducesDifferentKey()
    {
        var first = IdempotencyKeyGenerator.FromCreateCommand(BuildCommand());
        var second = IdempotencyKeyGenerator.FromCreateCommand(BuildCommand() with { Passengers = 4 });

        Assert.NotEqual(first, second);
    }

    private static CreateReservationCommand BuildCommand() =>
        new(
            "Juan Pérez",
            "Bogotá",
            "Aeropuerto El Dorado",
            new DateTime(2026, 4, 20, 10, 0, 30, DateTimeKind.Utc),
            2,
            ServiceType.Standard);
}
