namespace Data.Entities;

public class CreateCheckoutSessionRequest

{
    public  Guid userId { get; set; }
    public string CancelUrl { get; set; }
    public string SuccessUrl { get; set; }
}