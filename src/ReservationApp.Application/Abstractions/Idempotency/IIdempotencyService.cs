namespace ReservationApp.Application.Abstractions.Idempotency;

public interface IIdempotencyService
{
    Task<bool> ExistsAsync(string key, string operation, CancellationToken cancellationToken = default);

    Task RegisterAsync(string key, string operation, CancellationToken cancellationToken = default);
}
