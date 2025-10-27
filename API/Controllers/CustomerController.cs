using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/subscription")]
public class CustomerController : ControllerBase
{
    private readonly  ISubscriptionService _subscriptionService;

    public CustomerController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService;
    }
    [HttpGet("{id}")]
    public IActionResult GetSubscriptionType(Guid UserId)
    {
        if (UserId == Guid.Empty)
            return BadRequest("Invalid user ID");

        var subscriptions = _subscriptionService.GetByUser(UserId);

        if (subscriptions == null)
            return NotFound("User not found");

        if (!subscriptions.Any())
            return NoContent();

        return Ok(subscriptions);
    }
}