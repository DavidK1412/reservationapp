using Microsoft.EntityFrameworkCore;
using ReservationApp.Infrastructure.Persistence;

namespace ReservationApp.Infrastructure.Idempotency;

public sealed class EfIdempotencyStore(ReservationDbContext dbContext) : IIdempotencyStore
{
    public async Task<bool> ExistsAsync(string key, string operation, CancellationToken cancellationToken = default) =>
        await dbContext.IdempotencyRecords.AnyAsync(
            r => r.IdempotencyKey == key && r.Operation == operation,
            cancellationToken);

    public async Task AddAsync(IdempotencyRecord record, CancellationToken cancellationToken = default)
    {
        await dbContext.IdempotencyRecords.AddAsync(record, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
