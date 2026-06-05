using ReservationApp.Application.Reservations.Dtos;
using ReservationApp.Application.Reservations.Mappings;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.Reservations.GetAll;

public sealed class GetReservationsHandler(IReservationRepository repository)
{
    public async Task<IReadOnlyList<ReservationDto>> HandleAsync(CancellationToken cancellationToken = default)
    {
        var reservations = await repository.GetAllAsync(cancellationToken);
        return reservations.Select(ReservationMapper.ToDto).ToList();
    }
}
