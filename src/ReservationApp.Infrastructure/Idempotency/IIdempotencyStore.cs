namespace ReservationApp.Infrastructure.Idempotency;

public interface IIdempotencyStore
{
    Task<bool> ExistsAsync(string key, string operation, CancellationToken cancellationToken = default);

    Task AddAsync(IdempotencyRecord record, CancellationToken cancellationToken = default);
}
