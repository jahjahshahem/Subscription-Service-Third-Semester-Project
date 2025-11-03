using Data.Entities;

namespace Data;

public interface IPaymentService
{
    public interface IPaymentService
    {
        
        string GetCheckoutSession(string stripeCustomerId, object checkoutOptions);

        
        string GetBillingPortal(string stripeCustomerId, string returnUrl);

        
        IEnumerable<Invoice> GetInvoices(TimeSpan interval);

        
        void RefundInvoice(string invoiceId);

        
        Subscription? GetSubscription(string subscriptionId);

  
        void UpdateSubscription(Subscription subscription);
    }
}