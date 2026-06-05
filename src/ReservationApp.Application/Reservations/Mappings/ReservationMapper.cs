using ReservationApp.Application.Reservations.Dtos;
using ReservationApp.Domain.Aggregates.Reservations;

namespace ReservationApp.Application.Reservations.Mappings;

public static class ReservationMapper
{
    public static ReservationDto ToDto(Reservation reservation) =>
        new(
            reservation.Id,
            reservation.CustomerName,
            reservation.Origin,
            reservation.Destination,
            reservation.Date,
            reservation.Passengers,
            ToServiceTypeString(reservation.ServiceType),
            ToStatusString(reservation.Status),
            reservation.PriceCop,
            reservation.CreatedAt);

    public static ServiceType ParseServiceType(string value) =>
        value.Trim().ToLowerInvariant() switch
        {
            "standard" => ServiceType.Standard,
            "premium" => ServiceType.Premium,
            _ => throw new ArgumentException($"Tipo de servicio no válido: '{value}'.")
        };

    private static string ToServiceTypeString(ServiceType serviceType) =>
        serviceType switch
        {
            ServiceType.Standard => "standard",
            ServiceType.Premium => "premium",
            _ => throw new ArgumentOutOfRangeException(nameof(serviceType))
        };

    private static string ToStatusString(ReservationStatus status) =>
        status switch
        {
            ReservationStatus.Created => "created",
            ReservationStatus.Confirmed => "confirmed",
            ReservationStatus.Cancelled => "cancelled",
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
}
