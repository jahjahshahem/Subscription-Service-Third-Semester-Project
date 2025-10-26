namespace Data.Entities; 

/// <summary>
/// Represents a customer with an associated subscription and currency preference.
/// </summary>
public class Customer {
    public string Id { get; set; } = string.Empty;
    public string StripeCustomerId { get; set; } = string.Empty;  // External Stripe ID
    public string Currency { get; set; } = string.Empty;
    public Subscription? Subscription { get; set; } = null; // Navigation property.
    public List<Invoice> Invoices { get; set; } = new(); // Navigation property.
}
