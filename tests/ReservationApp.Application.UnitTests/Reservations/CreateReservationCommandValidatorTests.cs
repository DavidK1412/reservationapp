using ReservationApp.Application.Reservations.Create;
using ReservationApp.Application.UnitTests.TestDoubles;
using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Domain.Exceptions;

namespace ReservationApp.Application.UnitTests.Reservations;

public sealed class CreateReservationCommandValidatorTests
{
    private readonly FakeDateTimeProvider _clock = new();

    [Fact]
    public void Validate_EmptyCustomerName_ThrowsValidationException()
    {
        var command = BuildCommand() with { CustomerName = "  " };

        Assert.Throws<ValidationException>(() =>
            CreateReservationCommandValidator.Validate(command, _clock));
    }

    [Fact]
    public void Validate_PastDate_ThrowsValidationException()
    {
        var command = BuildCommand() with { Date = _clock.UtcNow.AddMinutes(-1) };

        Assert.Throws<ValidationException>(() =>
            CreateReservationCommandValidator.Validate(command, _clock));
    }

    private CreateReservationCommand BuildCommand() =>
        new(
            "Juan Pérez",
            "Bogotá",
            "Medellín",
            _clock.UtcNow.AddDays(2),
            2,
            ServiceType.Standard);
}
