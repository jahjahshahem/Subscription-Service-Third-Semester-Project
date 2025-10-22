namespace Data.Entities; 

/// <summary>
/// Represents an artist with a unique identifier and associated currency.
/// </summary>
public class Artist {
    public string Id { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
}
