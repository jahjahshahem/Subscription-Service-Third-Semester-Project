using Data.Entities;
using Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Service;

public class PaymentService : IPaymentService
{
    private readonly SubscriptionContext _context;
    private readonly IPaymentRepository _paymentRepository;
    private readonly ICustomerRepository _customerRepository; // Added this dependency
    
    public PaymentService(
        SubscriptionContext context, 
        IPaymentRepository paymentRepository,
        ICustomerRepository customerRepository) // Updated constructor
    {
        _context = context;
        _paymentRepository = paymentRepository;
        _customerRepository = customerRepository;
    }

    /// <inheritdoc />
    public string GetCheckoutSession(string stripeCustomerId, CreateCheckoutSessionRequest request)
    {
        if (string.IsNullOrWhiteSpace(stripeCustomerId))
            throw new ArgumentException("Stripe customer ID cannot be null or empty", nameof(stripeCustomerId));
        
        if (request == null)
            throw new ArgumentNullException(nameof(request));
        
        // Use CustomerRepository to validate customer
        var customer = _customerRepository.GetCustomer(stripeCustomerId);
        if (customer == null)
            throw new InvalidOperationException($"Customer with ID '{stripeCustomerId}' not found");

        throw new NotImplementedException("Stripe checkout session integration not implemented.");
    }

    /// <inheritdoc />
    public string GetBillingPortal(string stripeCustomerId, string returnUrl)
    {
        if (string.IsNullOrWhiteSpace(stripeCustomerId))
            throw new ArgumentException("Stripe customer ID cannot be null or empty", nameof(stripeCustomerId));
        
        // Using CustomerRepository
        var customer = _customerRepository.GetCustomer(stripeCustomerId);
        if (customer == null)
            throw new InvalidOperationException($"Customer with ID '{stripeCustomerId}' not found");

        throw new NotImplementedException("Stripe billing portal integration not implemented.");
    }

    /// <inheritdoc />
    public IEnumerable<Invoice> GetInvoices(TimeSpan interval)
    {
        if (interval <= TimeSpan.Zero)
            throw new ArgumentException("Time interval must be positive", nameof(interval));
        
        var startDate = DateTime.UtcNow.Subtract(interval);
        
        
        return _context.Invoices
            .Include(i => i.Customer)
            .Where(i => i.PeriodEnd >= startDate)
            .OrderByDescending(i => i.PeriodEnd)
            .AsNoTracking()
            .ToList();
    }

    /// <inheritdoc />
    public void RefundInvoice(string invoiceId)
    {
        if (string.IsNullOrWhiteSpace(invoiceId))
            throw new ArgumentException("Invoice ID cannot be null or empty", nameof(invoiceId));

        // Check if invoice exists using your existing context
        var invoice = _context.Invoices
            .Include(i => i.Customer)
            .FirstOrDefault(i => i.Id == invoiceId);
            
        if (invoice == null)
            throw new InvalidOperationException($"Invoice with ID '{invoiceId}' not found");

        throw new NotImplementedException("Stripe refund integration not implemented.");
    }

    /// <inheritdoc />
    public Subscription? GetSubscription(string subscriptionId)
    {
        if (string.IsNullOrWhiteSpace(subscriptionId))
            throw new ArgumentException("Subscription ID cannot be null or empty", nameof(subscriptionId));

        // This uses your existing PaymentRepository
        return _paymentRepository.GetSubscription(subscriptionId);
    }

    /// <inheritdoc />
    public void UpdateSubscription(Subscription subscription)
    {
        if (subscription == null)
            throw new ArgumentNullException(nameof(subscription));
        
        if (string.IsNullOrWhiteSpace(subscription.Id))
            throw new ArgumentException("Subscription ID cannot be null or empty", nameof(subscription.Id));
        
        _paymentRepository.UpdateSubscription(subscription);
    }
}