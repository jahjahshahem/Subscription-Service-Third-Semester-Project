using Data.Entities;

namespace Data.Repositories.Interfaces;

public interface IPaymentService {
    /// <summary>
    /// Creates a checkout session for the specified user
    /// </summary>
    string GetCheckoutSession(Guid userId, CreateCheckoutSessionRequest request);
    
    /// <summary>
    /// Creates a billing portal session for customer management
    /// </summary>
    string GetBillingPortal(Guid userId, string returnUrl);
    
    /// <summary>
    /// Processes a return for the specified invoice
    /// </summary>
    void ReturnInvoice(string invoiceId);
    
    /// <summary>
    /// Retrieves a subscription by its identifier
    /// </summary>
    Subscription? GetSubscription(string subscriptionId);
    
    /// <summary>
    /// Updates or inserts a subscription
    /// </summary>
    void UpdateSubscription(Subscription subscription);
}