using Data.Entities;

namespace Data.Repositories.Interfaces;

public interface IPaymentRepository { 
    /// <summary>
    /// Gets a subscription by its unique identifier
    /// </summary>
    Subscription? GetSubscription(string subscriptionId);
    
    /// <summary>
    /// Updates an existing subscription or creates a new one if not found
    /// </summary>
    void UpdateSubscription(Subscription subscription);
}