using Data.Entities;
using Domain.Services;

namespace Domain.UnitTests;

public class PaymentServiceUnitTests
{
    
    [Fact]
    public void GetCheckoutSession_WithEmptyUserId_ThrowsException()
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
    public void GetCheckoutSession_WithNullRequest_ThrowsException()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => service.GetCheckoutSession(Guid.NewGuid(), null)
        );
    }

    [Fact]
    public void GetBillingPortal_WithEmptyUserId_ThrowsException()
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
    public void GetBillingPortal_WithEmptyReturnUrl_ThrowsException()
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
    public void GetSubscription_WithEmptyId_ThrowsException()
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
    public void UpdateSubscription_WithNullSubscription_ThrowsException()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => service.UpdateSubscription(null)
        );
    }

    [Fact]
    public void UpdateSubscription_WithEmptySubscriptionId_ThrowsException()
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
    public void RefundInvoice_ThrowsNotImplemented()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<NotImplementedException>(
            () => service.RefundInvoice("inv_123")
        );
    }

    [Fact]
    public void ReturnInvoice_ThrowsNotImplemented()
    {
        // Arrange
        var service = new PaymentService(null, null, null);

        // Act & Assert
        Assert.Throws<NotImplementedException>(
            () => service.ReturnInvoice("inv_123")
        );
    }
}