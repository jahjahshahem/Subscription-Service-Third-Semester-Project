using Common.DTOs;

namespace Data.Entities;

/// <summary>
/// Represents a subscription for a customer, including details about its status, end date, and associated items.
/// </summary>
public class Subscription {
    public string Id { get; set; } = string.Empty;
    public SubscriptionStatus Status { get; set; }
    public DateTime? EndsAt { get; set; }

    public string CustomerId { get; set; } = string.Empty;
    public Customer? Customer { get; set; } = null;

    public List<SubscriptionItem> SubscriptionItems { get; set; } = new();
}