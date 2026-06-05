using ReservationApp.Application.Abstractions;
using ReservationApp.Domain.Exceptions;

namespace ReservationApp.Application.Reservations.Create;

public static class CreateReservationCommandValidator
{
    public static void Validate(CreateReservationCommand command, IDateTimeProvider clock)
    {
        if (string.IsNullOrWhiteSpace(command.CustomerName))
            throw new ValidationException("El nombre del cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.Origin))
            throw new ValidationException("El origen es obligatorio.");

        if (string.IsNullOrWhiteSpace(command.Destination))
            throw new ValidationException("El destino es obligatorio.");

        if (command.Passengers is < 1 or > 6)
            throw new ValidationException("El número de pasajeros debe estar entre 1 y 6.");

        if (string.Equals(command.Origin.Trim(), command.Destination.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new ValidationException("El origen y el destino deben ser distintos.");

        if (command.Date < clock.UtcNow)
            throw new ValidationException("La fecha de la reserva no puede estar en el pasado.");
    }
}
