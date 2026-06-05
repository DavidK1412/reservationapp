namespace ReservationApp.Domain.Services;

public interface IPricingPolicy
{
    decimal Calculate(PricingInput input);
}
