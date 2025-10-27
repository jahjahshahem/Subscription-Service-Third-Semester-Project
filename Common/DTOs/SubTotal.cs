namespace Common.DTOs;

/// <summary>
/// Represents a subtotal amount with associated currency and VAT (Value Added Tax) information.
/// </summary>
public class SubTotal {
    public double Amount { get; set; } = 0;
    public string CurrencyCode { get; set; } = string.Empty;
    public double VatAmount { get; set; } = 0;
}
