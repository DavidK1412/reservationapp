using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReservationApp.Application.Abstractions;
using ReservationApp.Infrastructure.Persistence;

namespace ReservationApp.Api.IntegrationTests;

public sealed class ReservationApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDateTimeProvider));
            if (descriptor is not null)
                services.Remove(descriptor);

            services.AddSingleton<IDateTimeProvider>(new FixedDateTimeProvider(
                new DateTime(2026, 4, 18, 8, 0, 0, DateTimeKind.Utc)));

            var dbName = $"IntegrationTests_{Guid.NewGuid():N}";
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ReservationDbContext>));
            if (dbContextDescriptor is not null)
                services.Remove(dbContextDescriptor);

            services.AddDbContext<ReservationDbContext>(options =>
                options.UseInMemoryDatabase(dbName));

            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ReservationDbContext>();
            db.Database.EnsureCreated();
        });
    }

    private sealed class FixedDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; } = utcNow;
    }
}
