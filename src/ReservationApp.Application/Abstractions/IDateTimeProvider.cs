namespace ReservationApp.Application.Abstractions;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
