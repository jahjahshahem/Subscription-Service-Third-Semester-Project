using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using System.IO;
using System.Threading.Tasks;

namespace API.Controllers;

[ApiController]
[Route("api/webhook")]
public class WebhookController : ControllerBase
{
    private readonly string _webhookSecret = ""; 
    
    [HttpPost]
    public async Task<IActionResult> Post()
    {

        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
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
                var session = stripeEvent.Data.Object as Stripe.Checkout.Session;
                if (session != null)
                {
                    var userId = Guid.Parse(session.Metadata["UserId"]);
                    await _subscriptionService.ActivateSubscription(userId, session.SubscriptionId);
                }
                break;
            case "customer.subscription.deleted":
                var subscription = stripeEvent.Data.Object as Stripe.Subscription;
                if (subscription != null)
                {
                    await _subscriptionService.CancelSubscription(subscription.Id);
                }
                break;
                
            case "invoice.payment_failed":
                var failedInvoice = stripeEvent.Data.Object as Stripe.Invoice;
                if (failedInvoice != null)
                {
                    await _subscriptionService.MarkPaymentFailed(failedInvoice.SubscriptionId);
                }
                break;
            case "invoice.paid":
                var paidInvoice = stripeEvent.Data.Object as Stripe.Invoice;
                if (paidInvoice != null)
                {
                    await _subscriptionService.ConfirmInvoicePaid(paidInvoice.SubscriptionId);
                }
                break;
            case "customer.subscription.updated":
                var updatedSub = stripeEvent.Data.Object as Stripe.Subscription;
                if (updatedSub != null)
                {
                    await _subscriptionService.UpdateSubscriptionPlan(updatedSub.Id, updatedSub.Plan.Id);
                }
                break;
            case "customer.deleted":
                var deletedCustomer = stripeEvent.Data.Object as Stripe.Customer;
                if (deletedCustomer != null)
                {
                    await _subscriptionService.RemoveCustomer(deletedCustomer.Id);
                }
                break;
            default:
                _logger.LogInformation("Unhandled Stripe event type: {Type}", stripeEvent.Type);
                break;
        }
        return Ok();
    }
}
