using Microsoft.EntityFrameworkCore;
using ReservationApp.Application.Abstractions.Idempotency;
using ReservationApp.Infrastructure.Idempotency;
using ReservationApp.Infrastructure.Persistence;

namespace ReservationApp.Idempotency.UnitTests;

public sealed class IdempotencyServiceTests
{
    [Fact]
    public async Task RegisterAsync_NewKey_PersistsRecord()
    {
        var sut = CreateService();

        await sut.RegisterAsync("key-1", "POST /reservations");

        var exists = await sut.ExistsAsync("key-1", "POST /reservations");
        Assert.True(exists);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateKey_ThrowsIdempotencyKeyAlreadyUsedException()
    {
        var sut = CreateService();
        await sut.RegisterAsync("key-1", "POST /reservations");

        await Assert.ThrowsAsync<IdempotencyKeyAlreadyUsedException>(() =>
            sut.RegisterAsync("key-1", "POST /reservations"));
    }

    [Fact]
    public async Task ExistsAsync_UnknownKey_ReturnsFalse()
    {
        var sut = CreateService();

        var exists = await sut.ExistsAsync("unknown", "POST /reservations");

        Assert.False(exists);
    }

    private static IdempotencyService CreateService()
    {
        var options = new DbContextOptionsBuilder<ReservationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var dbContext = new ReservationDbContext(options);
        var store = new EfIdempotencyStore(dbContext);
        return new IdempotencyService(store);
    }
}
