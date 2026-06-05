using ReservationApp.Application.Abstractions;
using ReservationApp.Application.Abstractions.Idempotency;
using ReservationApp.Application.Reservations.Dtos;
using ReservationApp.Application.Reservations.Mappings;
using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Domain.Exceptions;
using ReservationApp.Domain.Services;

namespace ReservationApp.Application.Reservations.Create;

public sealed class CreateReservationHandler(
    IIdempotencyService idempotencyService,
    IReservationRepository repository,
    IDateTimeProvider clock,
    IPricingPolicy pricingPolicy)
{
    public const string Operation = "POST /reservations";

    public async Task<ReservationDto> HandleAsync(CreateReservationCommand command, CancellationToken cancellationToken = default)
    {
        CreateReservationCommandValidator.Validate(command, clock);

        var idempotencyKey = IdempotencyKeyGenerator.FromCreateCommand(command);

        if (await idempotencyService.ExistsAsync(idempotencyKey, Operation, cancellationToken))
            throw new IdempotencyKeyAlreadyUsedException(idempotencyKey);

        var price = pricingPolicy.Calculate(new PricingInput(
            command.ServiceType,
            command.Passengers,
            command.Date,
            clock.UtcNow));

        var reservation = Reservation.Create(
            command.CustomerName,
            command.Origin,
            command.Destination,
            command.Date,
            command.Passengers,
            command.ServiceType,
            price,
            clock.UtcNow);

        if (await repository.ExistsByBusinessKeyAsync(reservation, cancellationToken))
            throw new DuplicateReservationException();

        await repository.AddAsync(reservation, cancellationToken);
        await idempotencyService.RegisterAsync(idempotencyKey, Operation, cancellationToken);

        return ReservationMapper.ToDto(reservation);
    }
}
