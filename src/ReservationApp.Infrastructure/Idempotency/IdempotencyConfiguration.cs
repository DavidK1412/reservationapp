using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ReservationApp.Infrastructure.Idempotency;

public sealed class IdempotencyConfiguration : IEntityTypeConfiguration<IdempotencyRecord>
{
    public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
    {
        builder.ToTable("idempotency_records");

        builder.HasKey(r => new { r.IdempotencyKey, r.Operation });

        builder.Property(r => r.IdempotencyKey)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(r => r.Operation)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.CreatedAt)
            .IsRequired();
    }
}
