namespace ReservationApp.Application.Abstractions.Idempotency;

public sealed class IdempotencyKeyAlreadyUsedException(string key)
    : Exception($"La Idempotency-Key '{key}' ya fue utilizada.");
