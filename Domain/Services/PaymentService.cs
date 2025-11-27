using Data;
using Data.Entities;
using Data.Interfaces;
using Data.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using Stripe;
using Customer = Data.Entities.Customer;
using Subscription = Data.Entities.Subscription;

namespace Domain.Services;


public class PaymentService : IPaymentService {
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IConfiguration _configuration;
    
    public PaymentService(
        IPaymentRepository paymentRepository,
        ICustomerRepository customerRepository,
        IConfiguration configuration) {
        
        _paymentRepository = paymentRepository;
        _customerRepository = customerRepository;
        _configuration = configuration;
    }

    /// <inheritdoc />
    public string GetCheckoutSession(Guid userId, CreateCheckoutSessionRequest request)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));

        if (request == null)
            throw new ArgumentNullException(nameof(request));
        
        var priceID = _configuration["Stripe:PriceID"];

        var options = new Stripe.Checkout.SessionCreateOptions
        {
            SuccessUrl = request.SuccessUrl,
            LineItems = new List<Stripe.Checkout.SessionLineItemOptions>
            {
                new Stripe.Checkout.SessionLineItemOptions
                {
                    Price = priceID,
                    Quantity = 1,
                },
            },
            Mode = "payment",
        };
        var service = new Stripe.Checkout.SessionService();
        Stripe.Checkout.Session session = service.Create(options);

        return session.Url;
    }

    /// <inheritdoc />
    public string GetBillingPortal(Guid userId, string returnUrl) {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID cannot be empty", nameof(userId));
        
        if (string.IsNullOrWhiteSpace(returnUrl))
            throw new ArgumentException("Return URL cannot be null or empty", nameof(returnUrl));


        Customer customer = _customerRepository.GetCustomer(userId);
        if (customer == null)
            throw new KeyNotFoundException($"Customer for user ID '{userId}' not found");

        
        var options = new Stripe.BillingPortal.SessionCreateOptions
        {
            Customer = customer.Id,
            ReturnUrl = returnUrl,
        };
        var service = new Stripe.BillingPortal.SessionService();
        Stripe.BillingPortal.Session session = service.Create(options);

        return session.Url;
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