using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Infrastructure.Persistence.Configurations;

public sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.CustomerName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.Origin)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.Destination)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(r => r.Date)
            .IsRequired();

        builder.Property(r => r.Passengers)
            .IsRequired();

        builder.Property(r => r.ServiceType)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(r => r.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(r => r.PriceCop)
            .HasColumnType("decimal(18,0)")
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();
    }
}
