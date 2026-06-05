using ReservationApp.Application.Exceptions;
using ReservationApp.Application.Reservations.Cancel;
using ReservationApp.Application.Reservations.Confirm;
using ReservationApp.Application.Reservations.GetAll;
using ReservationApp.Application.Reservations.GetById;
using ReservationApp.Application.UnitTests.TestDoubles;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.UnitTests.Reservations;

public sealed class ReservationHandlersTests
{
    private readonly FakeReservationRepository _repository = new();

    [Fact]
    public async Task GetById_WhenReservationExists_ReturnsDto()
    {
        var reservation = CreateReservation();
        await _repository.AddAsync(reservation);

        var result = await new GetReservationByIdHandler(_repository).HandleAsync(reservation.Id);

        Assert.Equal(reservation.Id, result.Id);
    }

    [Fact]
    public async Task GetById_WhenReservationDoesNotExist_ThrowsNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            new GetReservationByIdHandler(_repository).HandleAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task GetAll_ReturnsAllReservations()
    {
        await _repository.AddAsync(CreateReservation());
        await _repository.AddAsync(CreateReservation());

        var result = await new GetReservationsHandler(_repository).HandleAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task Confirm_UpdatesStatus()
    {
        var reservation = CreateReservation();
        await _repository.AddAsync(reservation);

        var result = await new ConfirmReservationHandler(_repository).HandleAsync(reservation.Id);

        Assert.Equal("confirmed", result.Status);
    }

    [Fact]
    public async Task Cancel_UpdatesStatus()
    {
        var reservation = CreateReservation();
        await _repository.AddAsync(reservation);

        var result = await new CancelReservationHandler(_repository).HandleAsync(reservation.Id);

        Assert.Equal("cancelled", result.Status);
    }

    [Fact]
    public async Task Confirm_WhenNotFound_ThrowsNotFoundException()
    {
        await Assert.ThrowsAsync<NotFoundException>(() =>
            new ConfirmReservationHandler(_repository).HandleAsync(Guid.NewGuid()));
    }

    private static Reservation CreateReservation() =>
        Reservation.Create(
            "Juan Pérez",
            "Bogotá",
            "Aeropuerto El Dorado",
            DateTime.UtcNow.AddDays(3),
            2,
            ServiceType.Standard,
            70_000m,
            DateTime.UtcNow);
}
