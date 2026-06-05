using ReservationApp.Application.Abstractions.Idempotency;

namespace ReservationApp.Application.UnitTests.TestDoubles;

internal sealed class FakeIdempotencyService : IIdempotencyService
{
    private readonly HashSet<(string Key, string Operation)> _keys = [];

    public bool KeyExists { get; set; }

    public IReadOnlyCollection<(string Key, string Operation)> RegisteredKeys => _keys;

    public Task<bool> ExistsAsync(string key, string operation, CancellationToken cancellationToken = default) =>
        Task.FromResult(KeyExists || _keys.Contains((key, operation)));

    public Task RegisterAsync(string key, string operation, CancellationToken cancellationToken = default)
    {
        if (_keys.Contains((key, operation)))
            throw new IdempotencyKeyAlreadyUsedException(key);

        _keys.Add((key, operation));
        return Task.CompletedTask;
    }
}
