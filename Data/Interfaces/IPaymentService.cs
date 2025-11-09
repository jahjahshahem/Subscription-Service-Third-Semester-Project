using Data.Entities;

namespace Data.Repositories.Interfaces;

public interface IPaymentService {
    /// <summary>
    /// Creates a checkout session for the specified customer
    /// </summary>
    string GetCheckoutSession(string stripeCustomerId, CreateCheckoutSessionRequest request);
    
    /// <summary>
    /// Creates a billing portal session for customer management
    /// </summary>
    string GetBillingPortal(string stripeCustomerId, string returnUrl);
    
    /// <summary>
    /// Retrieves invoices within the specified time interval
    /// </summary>
    IEnumerable<Invoice> GetInvoices(TimeSpan interval);
    
    /// <summary>
    /// Processes a refund for the specified invoice
    /// </summary>
    void RefundInvoice(string invoiceId);
    
    /// <summary>
    /// Retrieves a subscription by its identifier
    /// </summary>
    Subscription? GetSubscription(string subscriptionId);
    
    /// <summary>
    /// Updates or inserts a subscription
    /// </summary>
    void UpdateSubscription(Subscription subscription);
}