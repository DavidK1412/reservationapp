using ReservationApp.Application.Abstractions.Idempotency;
using ReservationApp.Application.Reservations.Create;
using ReservationApp.Application.UnitTests.TestDoubles;
using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Domain.Exceptions;
using ReservationApp.Domain.Services;

namespace ReservationApp.Application.UnitTests.Reservations;

public sealed class CreateReservationHandlerTests
{
    private readonly FakeIdempotencyService _idempotency = new();
    private readonly FakeReservationRepository _repository = new();
    private readonly FakeDateTimeProvider _clock = new();
    private readonly CreateReservationHandler _sut;

    public CreateReservationHandlerTests()
    {
        _sut = new CreateReservationHandler(
            _idempotency,
            _repository,
            _clock,
            new PricingPolicy());
    }

    [Fact]
    public async Task HandleAsync_ValidCommand_CreatesReservation()
    {
        var command = BuildCommand();

        var result = await _sut.HandleAsync(command);

        Assert.Single(_repository.Items);
        Assert.Equal("created", result.Status);
        Assert.Equal(66_500m, result.PriceCop);
    }

    [Fact]
    public async Task HandleAsync_DuplicateBusinessKeyWithDifferentPassengers_ThrowsDuplicateReservationException()
    {
        var command = BuildCommand();
        await _sut.HandleAsync(command);

        await Assert.ThrowsAsync<DuplicateReservationException>(() =>
            _sut.HandleAsync(command with { Passengers = 4 }));
    }

    [Fact]
    public async Task HandleAsync_DuplicateRequest_ThrowsIdempotencyKeyAlreadyUsedException()
    {
        var command = BuildCommand();
        await _sut.HandleAsync(command);

        await Assert.ThrowsAsync<IdempotencyKeyAlreadyUsedException>(() => _sut.HandleAsync(command));
    }

    [Fact]
    public async Task HandleAsync_RegistersGeneratedKeyAfterSuccess()
    {
        var command = BuildCommand();
        var expectedKey = IdempotencyKeyGenerator.FromCreateCommand(command);

        await _sut.HandleAsync(command);

        Assert.Contains((expectedKey, CreateReservationHandler.Operation), _idempotency.RegisteredKeys);
    }

    [Fact]
    public async Task HandleAsync_PastDate_ThrowsValidationException()
    {
        var command = BuildCommand() with { Date = _clock.UtcNow.AddHours(-1) };

        await Assert.ThrowsAsync<ValidationException>(() => _sut.HandleAsync(command));
    }

    private static CreateReservationCommand BuildCommand() =>
        new(
            "Juan Pérez",
            "Bogotá",
            "Aeropuerto El Dorado",
            new DateTime(2026, 4, 20, 10, 0, 0, DateTimeKind.Utc),
            2,
            ServiceType.Standard);
}
