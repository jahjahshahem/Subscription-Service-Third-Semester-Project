using Data.Entities;

namespace Data;

public interface IPaymentRepository
{ 
    Subscription? GetSubscription(string subscriptionId);
    void UpdateSubscription(Subscription subscription);
}