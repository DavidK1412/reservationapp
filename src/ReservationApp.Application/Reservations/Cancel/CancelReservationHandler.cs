using ReservationApp.Application.Exceptions;
using ReservationApp.Application.Reservations.Dtos;
using ReservationApp.Application.Reservations.Mappings;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.Reservations.Cancel;

public sealed class CancelReservationHandler(IReservationRepository repository)
{
    public async Task<ReservationDto> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var reservation = await repository.GetByIdAsync(id, cancellationToken);

        if (reservation is null)
            throw new NotFoundException($"No se encontró la reserva con id '{id}'.");

        reservation.Cancel();
        await repository.UpdateAsync(reservation, cancellationToken);

        return ReservationMapper.ToDto(reservation);
    }
}
