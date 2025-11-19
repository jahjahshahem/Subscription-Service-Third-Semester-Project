using Data.Repositories.Interfaces;
using Domain.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/payment")]
public class PaymentController : ControllerBase {
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService) {
        _paymentService = paymentService;
    }

    [HttpGet("checkout/{userId}")]
    public IActionResult GetCheckoutSession(Guid userId) {
        throw new NotImplementedException();
        return Ok();
    }

    [HttpGet("Billing/{userId}")]
    public IActionResult GetBillingSession(Guid userId) {
        throw new NotImplementedException();
        return Ok();
    }

}