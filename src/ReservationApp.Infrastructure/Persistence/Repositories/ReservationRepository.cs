using Microsoft.EntityFrameworkCore;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Infrastructure.Persistence.Repositories;

public sealed class ReservationRepository(ReservationDbContext dbContext) : IReservationRepository
{
    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Reservations.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Reservation>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Reservations
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<bool> ExistsByBusinessKeyAsync(
        Reservation reservation,
        CancellationToken cancellationToken = default)
    {
        var candidates = await dbContext.Reservations
            .Where(r => r.ServiceType == reservation.ServiceType)
            .ToListAsync(cancellationToken);

        return candidates.Any(r => r.HasSameBusinessKeyAs(reservation));
    }

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        await dbContext.Reservations.AddAsync(reservation, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
