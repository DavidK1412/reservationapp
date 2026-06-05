using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.UnitTests.TestDoubles;

internal sealed class FakeReservationRepository : IReservationRepository
{
    private readonly List<Reservation> _items = [];

    public IReadOnlyList<Reservation> Items => _items;

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(r => r.Id == id));

    public Task<IReadOnlyList<Reservation>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Reservation>>(_items.OrderByDescending(r => r.CreatedAt).ToList());

    public Task<bool> ExistsByBusinessKeyAsync(Reservation reservation, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Any(r => r.HasSameBusinessKeyAs(reservation)));

    public Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        _items.Add(reservation);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Reservation reservation, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}
