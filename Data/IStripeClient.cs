namespace Data;

public interface IStripeClient
 {
     string CreateCheckoutSession(string stripeCustomerId, object checkoutOptions);
     string CreateBillingPortal(string stripeCustomerId, string returnUrl);
     void RefundInvoiceAtProvider(string stripeInvoiceId);
 }