using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

public class PaymentRepository : IPaymentRepository // Need to implement Refund and GetInvoice
{
    private readonly DbContext _context;
    
    
    public PaymentRepository(DbContext context)
    {
        _context = context;
    }

    public Subscription? GetSubscription(string subscriptionId)
    {
        // No tracking because we just want to read
        return _context.Set<Subscription>()
            .AsNoTracking()
            .FirstOrDefault(s => s.Id == subscriptionId);
    }

    public void UpdateSubscription(Subscription subscription)
    {
        // UPSERT behavior:
        var set = _context.Set<Subscription>();
        var existing = set.FirstOrDefault(s => s.Id == subscription.Id);

        if (existing is null)
        {
            // Create (insert) when not found
            set.Add(subscription);
        }
        else
        {
            // Update existing fields
            _context.Entry(existing).CurrentValues.SetValues(subscription);
        }

        _context.SaveChanges();
    }
}
