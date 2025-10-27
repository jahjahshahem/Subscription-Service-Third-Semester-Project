using Microsoft.AspNetCore.Mvc;
using Stripe;

namespace API.Controllers;
[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }
    
    [HttpGet("checkout/{userId}")]
    public IActionResult GetCheckoutSession(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            return BadRequest("invalid user id");
        }
        
        var session = await _paymentService.CreateCheckoutSession(userId);

        if (session is null)
        {
            return NotFound("session not found");
        }
        
        return Ok();
    }

    [HttpGet("Billing/{userId}")]
    public IActionResult GetBillingSession(Guid userId)
    {
        if (userId == Guid.Empty)
        return BadRequest("Invalid user ID");

        var sessionUrl = await _paymentService.CreateBillingPortalSession(userId);

        if (sessionUrl is null)
            return NotFound("Unable to create billing session");
        
        return Ok();
    }
    
}