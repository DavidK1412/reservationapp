using ReservationApp.Application.Abstractions;

namespace ReservationApp.Application.UnitTests.TestDoubles;

internal sealed class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow { get; set; } = new(2026, 4, 18, 8, 0, 0, DateTimeKind.Utc);
}
