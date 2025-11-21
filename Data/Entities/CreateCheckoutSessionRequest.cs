namespace Data.Entities;

public class CreateCheckoutSessionRequest
{
    public string SubscriptionType { get; set; }
    public string Recurrence { get; set; }
    public string ReturnUrl { get; set; }
    public string SuccessUrl { get; set; }
}