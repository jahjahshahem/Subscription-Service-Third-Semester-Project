using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using System.IO;
using System.Threading.Tasks;
using Domain.Services;

namespace API.Controllers;

[ApiController]
[Route("api/v1/webhook")]
public class WebhookController : ControllerBase
{
    private readonly string _webhookSecret; 
    private readonly ISubscriptionService _subscriptionService;

    public WebhookController(ISubscriptionService subscriptionService) {
        _subscriptionService = subscriptionService;
        _webhookSecret = Environment.GetEnvironmentVariable("STRIPE_WEBHOOK_SECRET") ?? "";
    }
    
    
    [HttpPost]
    public async Task<IActionResult> WebhookReceive()
    {
        string json;
        using (var reader = new StreamReader(Request.Body)) {
            json = await reader.ReadToEndAsync();
        }
        Event stripeEvent;
        
        try
        {
            stripeEvent = EventUtility.ConstructEvent(
                json,
                Request.Headers["Stripe-Signature"],
                _webhookSecret
            );
        }
        catch
        {
            return BadRequest();
        }
        
        switch (stripeEvent.Type)
        {
            case "checkout.session.completed":
                throw new NotImplementedException();
                break;
            case "customer.subscription.deleted":
                throw new NotImplementedException();
                break;
            case "invoice.payment_failed":
                throw new NotImplementedException();
                break;
            case "invoice.paid":
                throw new NotImplementedException();
                break;
            case "customer.subscription.updated":
                throw new NotImplementedException();
                break;
            case "customer.deleted":
                throw new NotImplementedException();
                break;
            default:
                throw new NotImplementedException();
                break;
        }
        return Ok();
    }
}
