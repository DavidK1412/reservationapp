using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReservationApp.Application.Abstractions;
using ReservationApp.Application.Abstractions.Idempotency;
using ReservationApp.Application.Reservations.Cancel;
using ReservationApp.Application.Reservations.Confirm;
using ReservationApp.Application.Reservations.Create;
using ReservationApp.Application.Reservations.GetAll;
using ReservationApp.Application.Reservations.GetById;
using ReservationApp.Domain.Aggregates.Reservations;
using ReservationApp.Domain.Services;
using ReservationApp.Infrastructure.Idempotency;
using ReservationApp.Infrastructure.Persistence;
using ReservationApp.Infrastructure.Persistence.Repositories;
using ReservationApp.Infrastructure.Time;

namespace ReservationApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<ReservationDbContext>(options =>
            options.UseInMemoryDatabase("ReservationsDb"));

        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IIdempotencyStore, EfIdempotencyStore>();
        services.AddScoped<IIdempotencyService, IdempotencyService>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddSingleton<IPricingPolicy, PricingPolicy>();

        services.AddScoped<CreateReservationHandler>();
        services.AddScoped<GetReservationByIdHandler>();
        services.AddScoped<GetReservationsHandler>();
        services.AddScoped<ConfirmReservationHandler>();
        services.AddScoped<CancelReservationHandler>();

        return services;
    }
}
