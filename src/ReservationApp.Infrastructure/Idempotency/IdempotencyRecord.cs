namespace ReservationApp.Infrastructure.Idempotency;

public sealed class IdempotencyRecord
{
    public string IdempotencyKey { get; set; } = string.Empty;

    public string Operation { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
