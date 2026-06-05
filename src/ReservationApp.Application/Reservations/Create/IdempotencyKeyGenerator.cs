using System.Security.Cryptography;
using System.Text;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.Reservations.Create;

public static class IdempotencyKeyGenerator
{
    public static string FromCreateCommand(CreateReservationCommand command)
    {
        var payload = string.Join('|',
            Normalize(command.CustomerName),
            Normalize(command.Origin),
            Normalize(command.Destination),
            TruncateToMinute(command.Date).ToString("O"),
            command.Passengers,
            command.ServiceType);

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    private static string Normalize(string value) => value.Trim().ToUpperInvariant();

    private static DateTime TruncateToMinute(DateTime value) =>
        new(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0, value.Kind);
}
