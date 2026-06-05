using ReservationApp.Application.Exceptions;
using ReservationApp.Application.Reservations.Dtos;
using ReservationApp.Application.Reservations.Mappings;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.Reservations.GetById;

public sealed class GetReservationByIdHandler(IReservationRepository repository)
{
    public async Task<ReservationDto> HandleAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var reservation = await repository.GetByIdAsync(id, cancellationToken);

        if (reservation is null)
            throw new NotFoundException($"No se encontró la reserva con id '{id}'.");

        return ReservationMapper.ToDto(reservation);
    }
}
