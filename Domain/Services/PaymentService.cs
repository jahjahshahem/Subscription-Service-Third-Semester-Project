using Data;
using Data.Entities;
using Data.Repositories.Interfaces;
using Stripe;
using Subscription = Data.Entities.Subscription;

namespace Domain.Services;

public class PaymentService : IPaymentService {
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICustomerRepository _customerRepository; 
    
    public PaymentService(
        IPaymentRepository paymentRepository,
        ICustomerRepository customerRepository) {
        _paymentRepository = paymentRepository;
        _customerRepository = customerRepository;
    }

    /// <inheritdoc />
    public string GetCheckoutSession(Guid userId, CreateCheckoutSessionRequest request) {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));
        
        if (request == null)
            throw new ArgumentNullException(nameof(request));
        
        throw new NotImplementedException("Stripe checkout session integration not implemented.");
    }

    /// <inheritdoc />
    public string GetBillingPortal(Guid userId, string returnUrl) {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));
        
        if (string.IsNullOrWhiteSpace(returnUrl))
            throw new ArgumentException("Return URL cannot be null or empty", nameof(returnUrl));
        
        throw new NotImplementedException("Stripe billing portal integration not implemented.");
    }

    /// <inheritdoc />
    public void RefundInvoice(string invoiceId) {
        throw new NotImplementedException();
    }

    public void ReturnInvoice(string invoiceId) {
        throw new NotImplementedException();
    }

    /// <inheritdoc />
    public Subscription? GetSubscription(string subscriptionId) {
        if (string.IsNullOrWhiteSpace(subscriptionId))
            throw new ArgumentException("Subscription ID cannot be null or empty", nameof(subscriptionId));

        return _paymentRepository.GetSubscription(subscriptionId);
    }

    /// <inheritdoc />
    public void UpdateSubscription(Subscription subscription) {
        if (subscription == null)
            throw new ArgumentNullException(nameof(subscription));
        
        if (string.IsNullOrWhiteSpace(subscription.Id))
            throw new ArgumentException("Subscription ID cannot be null or empty", nameof(subscription.Id));
        
        _paymentRepository.UpdateSubscription(subscription);
    }
}