using Microsoft.EntityFrameworkCore;
using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Infrastructure.Idempotency;

namespace ReservationApp.Infrastructure.Persistence;

public sealed class ReservationDbContext(DbContextOptions<ReservationDbContext> options) : DbContext(options)
{
    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<IdempotencyRecord> IdempotencyRecords => Set<IdempotencyRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReservationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
