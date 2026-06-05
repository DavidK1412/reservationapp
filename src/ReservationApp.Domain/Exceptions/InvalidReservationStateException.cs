namespace ReservationApp.Domain.Exceptions;

public sealed class InvalidReservationStateException(string message)
    : DomainException(message);
