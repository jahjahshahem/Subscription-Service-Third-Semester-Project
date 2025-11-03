using Data.Entities;
using Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Data.Repositories;

public class PaymentRepository : IPaymentRepository 
{
    private readonly SubscriptionContext _context;
    
    public PaymentRepository(SubscriptionContext context) 
    {
        _context = context;
    }

    /// <inheritdoc />
    public Subscription? GetSubscription(string subscriptionId) 
    {
        // No tracking because we just want to read
        return _context.Subscriptions
            .AsNoTracking()
            .FirstOrDefault(s => s.Id == subscriptionId);
    }

    /// <inheritdoc />
    public void UpdateSubscription(Subscription subscription)
    {
        // UPSERT behavior:
        // Using Find() for primary key lookup as recommended by André
        var existing = _context.Subscriptions.Find(subscription.Id);

        if (existing is null) 
        {
            // Create (insert) when not found
            _context.Subscriptions.Add(subscription);
        }
        else 
        {
            // Update existing fields
            _context.Entry(existing).CurrentValues.SetValues(subscription);
        }

        _context.SaveChanges();
    }
}