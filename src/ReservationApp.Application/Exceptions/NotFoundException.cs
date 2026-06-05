namespace ReservationApp.Application.Exceptions;

public sealed class NotFoundException(string message) : Exception(message);
