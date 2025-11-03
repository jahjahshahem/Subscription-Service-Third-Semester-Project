using Data.Entities;

namespace Data;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _repo;
    private readonly IStripeClient _stripeClient;

    public PaymentService(IPaymentRepository repo, IStripeClient stripeClient)
    {
        _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        _stripeClient = stripeClient ?? throw new ArgumentNullException(nameof(stripeClient));
    }

    public string GetCheckoutSession(string stripeCustomerId, object checkoutOptions)
    {
        return _stripeClient.CreateCheckoutSession(stripeCustomerId, checkoutOptions);
    }

    public string GetBillingPortal(string stripeCustomerId, string returnUrl)
    {
        return _stripeClient.CreateBillingPortal(stripeCustomerId, returnUrl);
    }

    public IEnumerable<Invoice> GetInvoices(TimeSpan interval)
    {
        return _repo.GetInvoices(interval);
    }

    public void RefundInvoice(string invoiceId)
    {
        var invoice = _repo.GetInvoices(TimeSpan.FromDays(3650)).FirstOrDefault(i => i.Id == invoiceId);
        if (invoice == null) throw new ArgumentException("Invoice not found", nameof(invoiceId));

        if (!string.IsNullOrEmpty(invoice.StripeInvoiceId))
        {
            _stripeClient.RefundInvoiceAtProvider(invoice.StripeInvoiceId);
        }

        _repo.RefundInvoice(invoiceId);
    }

    public Subscription? GetSubscription(string subscriptionId)
    {
        return _repo.GetSubscription(subscriptionId);
    }

    public void UpdateSubscription(Subscription subscription)
    {
        if (subscription == null) throw new ArgumentNullException(nameof(subscription));

        // business logic - next group meeting 

        _repo.UpdateSubscription(subscription);
    }
}