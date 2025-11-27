using Data.Entities;
using Domain.Services;

namespace Domain.IntegrationTests;

public class PaymentServiceTests
{
    [Fact]
    public void GetCheckoutSession_throws_when_userId_empty()
    {
        // Arrange
        var service = new PaymentService(null, null, null);
        var request = new CreateCheckoutSessionRequest 
        { 
            SuccessUrl = "https://example.com/success" 
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => service.GetCheckoutSession(Guid.Empty, request)
        );
        Assert.Contains("User ID cannot be empty", exception.Message);
    }

    [Fact]
    public void GetCheckoutSession_throws_when_request_null()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => service.GetCheckoutSession(Guid.NewGuid(), null)
        );
    }
    
    [Fact]
    public void GetBillingPortal_throws_when_userId_empty()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => service.GetBillingPortal(Guid.Empty, "https://example.com")
        );
        Assert.Contains("User ID cannot be empty", exception.Message);
    }

    [Fact]
    public void GetBillingPortal_throws_when_returnUrl_empty()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => service.GetBillingPortal(Guid.NewGuid(), "")
        );
        Assert.Contains("Return URL cannot be null or empty", exception.Message);
    }

    [Fact]
    public void GetSubscription_throws_when_subscriptionId_empty()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => service.GetSubscription("")
        );
        Assert.Contains("Subscription ID cannot be null or empty", exception.Message);
    }

    [Fact]
    public void UpdateSubscription_throws_when_subscription_null()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => service.UpdateSubscription(null)
        );
    }

    [Fact]
    public void UpdateSubscription_throws_when_subscriptionId_empty()
    {
        // Arrange
        var service = new PaymentService(null, null, null);
        var subscription = new Subscription { Id = "" };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(
            () => service.UpdateSubscription(subscription)
        );
        Assert.Contains("Subscription ID cannot be null or empty", exception.Message);
    }

    [Fact]
    public void RefundInvoice_throws_not_implemented()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<NotImplementedException>(
            () => service.RefundInvoice("test")
        );
    }

    [Fact]
    public void ReturnInvoice_throws_not_implemented()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<NotImplementedException>(
            () => service.ReturnInvoice("test")
        );
    }
}