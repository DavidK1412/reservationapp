namespace ReservationApp.Domain.Exceptions;

public sealed class ValidationException(string message) : DomainException(message);
