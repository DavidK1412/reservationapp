using ReservationApp.Application.Abstractions.Idempotency;

namespace ReservationApp.Infrastructure.Idempotency;

public sealed class IdempotencyService(IIdempotencyStore store) : IIdempotencyService
{
    public Task<bool> ExistsAsync(string key, string operation, CancellationToken cancellationToken = default) =>
        store.ExistsAsync(key, operation, cancellationToken);

    public async Task RegisterAsync(string key, string operation, CancellationToken cancellationToken = default)
    {
        if (await store.ExistsAsync(key, operation, cancellationToken))
            throw new IdempotencyKeyAlreadyUsedException(key);

        await store.AddAsync(new IdempotencyRecord
        {
            IdempotencyKey = key,
            Operation = operation,
            CreatedAt = DateTime.UtcNow
        }, cancellationToken);
    }
}
