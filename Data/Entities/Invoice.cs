using Common.DTOs;

namespace Data.Entities;

/// <summary>
/// Represents an invoice associated with a customer, detailing the billing period and payment status.
/// </summary>
public class Invoice {
    public string Id { get; set; } = string.Empty;
    public bool IsPaid { get; set; }
    public DateTime PeriodEnd { get; set; }
    public SubTotal SubTotal { get; set; } = new();

    public string CustomerId { get; set; } = string.Empty;
    public Customer? Customer { get; set; } = null; // Navigation property.
    public string? StripeInvoiceId { get; set; }
}
