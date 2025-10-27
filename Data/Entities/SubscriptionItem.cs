namespace Data.Entities;

/// <summary>
/// Represents an item within a subscription, detailing the specific product and quantity associated with the subscription.
/// </summary>
public class SubscriptionItem {
    public string Id { get; set; } = string.Empty;
    public string PriceId { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;

    public string SubscriptionId { get; set; } = string.Empty;
    public Subscription? Subscription { get; set; } = null; // Navigation property.
}
