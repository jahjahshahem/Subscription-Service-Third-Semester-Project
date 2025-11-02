using Microsoft.AspNetCore.Mvc;
using Domain.Services;
using Data.Entities;

namespace API.Controllers;

[ApiController]
[Route("api/customer")]
public class CustomerController : ControllerBase
{
    private readonly  ISubscriptionService _subscriptionService;

    public CustomerController(ISubscriptionService subscriptionService)
    {
        _subscriptionService = subscriptionService ?? throw new ArgumentNullException(nameof(subscriptionService));
    }
    [HttpGet("{id}")]
    public IActionResult GetSubscriptionType(Guid UserId)
    {
        if (UserId == Guid.Empty)
            return BadRequest("Invalid user ID");

        //var subscription = _subscriptionService.GetByUser(UserId);
        Subscription subscription = default;
        throw new NotImplementedException();
        
        if (subscription == null)
            return NotFound("User not found");

        return Ok(subscription);
    }
}