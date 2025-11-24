using Data.Entities;
using Data.Repositories.Interfaces;

namespace Data.Services;

public class PaymentService : IPaymentService
{
    private readonly SubscriptionContext _context;
    private readonly IPaymentRepository _paymentRepository;
    
    public PaymentService(SubscriptionContext context, IPaymentRepository paymentRepository) {
        _context = context;
        _paymentRepository = paymentRepository;
    }

    /// <inheritdoc />
    public string GetCheckoutSession(string stripeCustomerId, CreateCheckoutSessionRequest request) {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public string GetBillingPortal(string stripeCustomerId, string returnUrl) {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public IEnumerable<Invoice> GetInvoices(TimeSpan interval) {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public void RefundInvoice(string invoiceId) {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public Subscription? GetSubscription(string subscriptionId) {
        return _paymentRepository.GetSubscription(subscriptionId);
    }

    /// <inheritdoc />
    public void UpdateSubscription(Subscription subscription) {
        _paymentRepository.UpdateSubscription(subscription);
    }
}