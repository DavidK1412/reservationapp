using Microsoft.EntityFrameworkCore;
using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Infrastructure.Persistence;
using ReservationApp.Infrastructure.Persistence.Repositories;

namespace ReservationApp.Infrastructure.UnitTests.Persistence;

public sealed class ReservationRepositoryTests
{
    [Fact]
    public async Task AddAndGetById_ReturnsReservation()
    {
        var repository = CreateRepository();
        var reservation = CreateReservation();

        await repository.AddAsync(reservation);
        var result = await repository.GetByIdAsync(reservation.Id);

        Assert.NotNull(result);
        Assert.Equal(reservation.CustomerName, result!.CustomerName);
    }

    [Fact]
    public async Task ExistsByBusinessKeyAsync_DetectsDuplicate()
    {
        var repository = CreateRepository();
        var first = CreateReservation();
        var second = Reservation.Create(
            "juan pérez",
            "bogotá",
            "Aeropuerto El Dorado",
            new DateTime(2026, 4, 20, 10, 0, 0, DateTimeKind.Utc),
            3,
            ServiceType.Standard,
            96_000m,
            DateTime.UtcNow);

        await repository.AddAsync(first);

        var exists = await repository.ExistsByBusinessKeyAsync(second);

        Assert.True(exists);
    }

    [Fact]
    public async Task GetAll_ReturnsReservationsOrderedByCreatedAtDescending()
    {
        var repository = CreateRepository();
        var older = Reservation.Create(
            "A", "Bogotá", "Medellín", DateTime.UtcNow.AddDays(2), 2,
            ServiceType.Standard, 70_000m, DateTime.UtcNow.AddMinutes(-5));
        var newer = Reservation.Create(
            "B", "Bogotá", "Cali", DateTime.UtcNow.AddDays(3), 2,
            ServiceType.Standard, 70_000m, DateTime.UtcNow);

        await repository.AddAsync(older);
        await repository.AddAsync(newer);

        var results = await repository.GetAllAsync();

        Assert.Equal(newer.Id, results[0].Id);
    }

    private static ReservationRepository CreateRepository()
    {
        var options = new DbContextOptionsBuilder<ReservationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ReservationRepository(new ReservationDbContext(options));
    }

    private static Reservation CreateReservation() =>
        Reservation.Create(
            "Juan Pérez",
            "Bogotá",
            "Aeropuerto El Dorado",
            new DateTime(2026, 4, 20, 10, 0, 0, DateTimeKind.Utc),
            3,
            ServiceType.Standard,
            96_000m,
            DateTime.UtcNow);
}
