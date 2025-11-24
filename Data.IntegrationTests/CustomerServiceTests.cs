using Common.DTOs;
using Data.Entities;
using Data.Repositories;
using Data.Services;
using Microsoft.EntityFrameworkCore;
using Stripe;

namespace Data.IntegrationTests;

public class CustomerServiceTests {
    
    // Test double for Stripe CustomerService
    private class TestStripeCustomerService : Stripe.CustomerService {
        private readonly List<Stripe.Customer> _customers = new();

        public override Stripe.Customer Create(CustomerCreateOptions options, RequestOptions requestOptions = null)
        {
            var customer = new Stripe.Customer
            {
                Id = "cus_test_" + Guid.NewGuid().ToString("N").Substring(0, 8),
                Email = options.Email,
                Metadata = options.Metadata
            };
            _customers.Add(customer);
            return customer;
        }
    }

    [Fact]
    public void Can_create_customer_using_service() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_Create")
            .Options;

        var userId = Guid.NewGuid();
        var email = "test@example.com";
        var currency = "DKK";

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified

            var customer = service.CreateCustomer(userId, email, currency);
            
            Assert.NotNull(customer);
            Assert.Equal(userId, customer.UserId);
            Assert.Equal(currency, customer.Currency);
            Assert.StartsWith("cus_test_", customer.Id);
        }

        // Verify it was saved to database
        using (var context = new SubscriptionContext(options)) {
            var savedCustomer = context.Customers.FirstOrDefault(c => c.UserId == userId);
            Assert.NotNull(savedCustomer);
            Assert.Equal(userId, savedCustomer.UserId);
            Assert.Equal(currency, savedCustomer.Currency);
        }
    }

    [Fact]
    public void Can_get_customer_by_userId_using_service() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_GetByUserId")
            .Options;

        var userId = Guid.NewGuid();

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Entities.Customer { Id = "cust_123", UserId = userId, Currency = "DKK" }; // Fully qualified
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified
            var result = service.GetCustomer(userId);

            Assert.NotNull(result);
            Assert.Equal("cust_123", result.Id);
            Assert.Equal(userId, result.UserId);
            Assert.Equal("DKK", result.Currency);
        }
    }

    [Fact]
    public void Can_get_customer_by_customerId_using_service() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_GetByCustomerId")
            .Options;

        var customerId = "cust_123";

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Entities.Customer { Id = customerId, UserId = Guid.NewGuid(), Currency = "EUR" }; // Fully qualified
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified
            var result = service.GetCustomer(customerId);

            Assert.NotNull(result);
            Assert.Equal(customerId, result.Id);
            Assert.Equal("EUR", result.Currency);
        }
    }

    [Fact]
    public void GetCustomer_returns_null_when_not_found_using_service() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_NotFound")
            .Options;

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified

            var result = service.GetCustomer(Guid.NewGuid());

            Assert.Null(result);
        }
    }

    [Fact]
    public void Can_delete_customer_by_userId_using_service() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_DeleteByUserId")
            .Options;

        var userId = Guid.NewGuid();
        var customerId = "cust_to_delete";

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Entities.Customer { Id = customerId, UserId = userId, Currency = "USD" }; // Fully qualified
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified
            
            service.DeleteCustomer(userId);
        }

        // Verify it was deleted
        using (var context = new SubscriptionContext(options)) {
            var deletedCustomer = context.Customers.FirstOrDefault(c => c.UserId == userId);
            Assert.Null(deletedCustomer);
        }
    }

    [Fact]
    public void Can_delete_customer_by_customerId_using_service() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_DeleteByCustomerId")
            .Options;

        var customerId = "cust_to_delete";
        var customer = new Entities.Customer { Id = customerId, UserId = Guid.NewGuid(), Currency = "USD" }; // Fully qualified

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified
            
            service.DeleteCustomer(customerId);
        }

        // Verify it was deleted
        using (var context = new SubscriptionContext(options)) {
            var deletedCustomer = context.Customers.FirstOrDefault(c => c.Id == customerId);
            Assert.Null(deletedCustomer);
        }
    }

    [Fact]
    public void DeleteCustomer_throws_when_customer_not_found() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_DeleteNotFound")
            .Options;

        var nonExistentUserId = Guid.NewGuid();

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified

            var exception = Assert.Throws<KeyNotFoundException>(() => 
                service.DeleteCustomer(nonExistentUserId));
            
            Assert.Equal("Customer not found", exception.Message);
        }
    }

    [Fact]
    public void Can_get_subscription_by_userId_using_service() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_GetSubscription")
            .Options;

        var userId = Guid.NewGuid();
        var endsAt = DateTime.UtcNow.AddDays(30);

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Entities.Customer { Id = userId.ToString(), UserId = userId, Currency = "USD" }; // Fully qualified
            var subscription = new Entities.Subscription { 
                Id = "sub_1", 
                Status = SubscriptionStatus.Active, 
                CustomerId = userId.ToString(), 
                EndsAt = endsAt 
            };
            
            context.Customers.Add(customer);
            context.Subscriptions.Add(subscription);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified
            var result = service.GetSubscription(userId);

            Assert.NotNull(result);
            Assert.Equal("sub_1", result.Id);
            Assert.Equal(SubscriptionStatus.Active, result.Status);
        }
    }

    [Fact]
    public void GetSubscription_returns_null_when_no_subscription_exists() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_NoSubscription")
            .Options;

        var userId = Guid.NewGuid();

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Entities.Customer { Id = userId.ToString(), UserId = userId, Currency = "USD" }; // Fully qualified
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService); // Fully qualified
            var result = service.GetSubscription(userId);

            Assert.Null(result);
        }
    }
    
    [Fact]
    public void DeleteCustomer_throws_KeyNotFoundException_when_userId_not_found() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_DeleteNotFoundByUserId")
            .Options;

        var nonExistentUserId = Guid.NewGuid();

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService);

            var exception = Assert.Throws<KeyNotFoundException>(() => 
                service.DeleteCustomer(nonExistentUserId));
        
            Assert.Equal("Customer not found", exception.Message);
        }
    }

    [Fact]
    public void DeleteCustomer_throws_KeyNotFoundException_when_customerId_not_found() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerServiceTest_DeleteNotFoundByCustomerId")
            .Options;

        var nonExistentCustomerId = "non_existent_customer";

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);
            var stripeService = new TestStripeCustomerService();
            var service = new Services.CustomerService(repository, stripeService);

            var exception = Assert.Throws<KeyNotFoundException>(() => 
                service.DeleteCustomer(nonExistentCustomerId));
        
            Assert.Equal("Customer not found", exception.Message);
        }
    }
}