using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Domain.Exceptions;

namespace ReservationApp.Domain.UnitTests.Aggregates;

public sealed class ReservationTests
{
    private static readonly DateTime CreatedAt = new(2026, 4, 18, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_ValidData_ReturnsCreatedReservation()
    {
        var reservation = CreateReservation();

        Assert.NotEqual(Guid.Empty, reservation.Id);
        Assert.Equal(ReservationStatus.Created, reservation.Status);
        Assert.Equal(96_000m, reservation.PriceCop);
        Assert.Equal("Juan Pérez", reservation.CustomerName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void Create_InvalidPassengers_ThrowsValidationException(int passengers)
    {
        var exception = Assert.Throws<ValidationException>(() =>
            Reservation.Create("Juan", "Bogotá", "Medellín", DateTime.UtcNow.AddDays(1), passengers,
                ServiceType.Standard, 50_000m, CreatedAt));

        Assert.Contains("pasajeros", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Create_SameOriginAndDestination_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() =>
            Reservation.Create("Juan", "Bogotá", "bogotá", DateTime.UtcNow.AddDays(1), 2,
                ServiceType.Standard, 50_000m, CreatedAt));
    }

    [Fact]
    public void Confirm_FromCreated_ChangesStatusToConfirmed()
    {
        var reservation = CreateReservation();

        reservation.Confirm();

        Assert.Equal(ReservationStatus.Confirmed, reservation.Status);
    }

    [Fact]
    public void Confirm_WhenCancelled_ThrowsInvalidReservationStateException()
    {
        var reservation = CreateReservation();
        reservation.Cancel();

        Assert.Throws<InvalidReservationStateException>(() => reservation.Confirm());
    }

    [Fact]
    public void Confirm_WhenAlreadyConfirmed_ThrowsInvalidReservationStateException()
    {
        var reservation = CreateReservation();
        reservation.Confirm();

        Assert.Throws<InvalidReservationStateException>(() => reservation.Confirm());
    }

    [Fact]
    public void Cancel_FromCreated_ChangesStatusToCancelled()
    {
        var reservation = CreateReservation();

        reservation.Cancel();

        Assert.Equal(ReservationStatus.Cancelled, reservation.Status);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_ThrowsInvalidReservationStateException()
    {
        var reservation = CreateReservation();
        reservation.Cancel();

        Assert.Throws<InvalidReservationStateException>(() => reservation.Cancel());
    }

    [Fact]
    public void HasSameBusinessKeyAs_WithEquivalentValues_ReturnsTrue()
    {
        var first = CreateReservation();
        var second = Reservation.Create(
            "  juan pérez ",
            "BOGOTÁ",
            "Aeropuerto El Dorado",
            new DateTime(2026, 4, 20, 10, 0, 30, DateTimeKind.Utc),
            3,
            ServiceType.Standard,
            96_000m,
            CreatedAt);

        Assert.True(first.HasSameBusinessKeyAs(second));
    }

    [Fact]
    public void HasSameBusinessKeyAs_WithDifferentServiceType_ReturnsFalse()
    {
        var first = CreateReservation();
        var second = Reservation.Create(
            "Juan Pérez",
            "Bogotá",
            "Aeropuerto El Dorado",
            new DateTime(2026, 4, 20, 10, 0, 0, DateTimeKind.Utc),
            3,
            ServiceType.Premium,
            96_000m,
            CreatedAt);

        Assert.False(first.HasSameBusinessKeyAs(second));
    }

    private static Reservation CreateReservation() =>
        Reservation.Create(
            "Juan Pérez",
            "Bogotá",
            "Aeropuerto El Dorado",
            new DateTime(2026, 4, 20, 10, 0, 0, DateTimeKind.Utc),
            3,
            ServiceType.Standard,
            96_000m,
            CreatedAt);
}
