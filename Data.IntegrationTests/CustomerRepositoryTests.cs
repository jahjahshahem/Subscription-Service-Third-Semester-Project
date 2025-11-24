using Common.DTOs;
using Data.Entities;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Data.IntegrationTests;

public class CustomerRepositoryTests
{
    [Fact]
    public void Can_create_customer_to_database() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_Create")
            .Options;

        var customer = new Customer { Id = "cust_1", Currency = "USD" };

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);

            repository.CreateCustomer(customer);
        }

        using (var context = new SubscriptionContext(options)) {
            var savedCustomer = context.Customers.FirstOrDefault(c => c.Id == "cust_1");

            Assert.NotNull(savedCustomer);
            Assert.Equal("cust_1", savedCustomer.Id);
            Assert.Equal("USD", savedCustomer.Currency);
        }
    }

    [Fact]
    public void Can_get_customer_by_string_id_using_repository() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_GetById")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Customer { Id = "cust_123", Currency = "DKK" };
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var result = repository.GetCustomer("cust_123");

            Assert.NotNull(result);
            Assert.Equal("cust_123", result.Id);
            Assert.Equal("DKK", result.Currency);
        }
    }

    [Fact]
    public void Can_get_customer_by_guid_userid_using_repository() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_GetByGuid")
            .Options;

        var userId = Guid.NewGuid();

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Customer { Id = userId.ToString(), Currency = "EUR" };
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var result = repository.GetCustomer(userId);

            Assert.NotNull(result);
            Assert.Equal(userId.ToString(), result.Id);
            Assert.Equal("EUR", result.Currency);
        }
    }

    [Fact]
    public void GetCustomer_returns_null_when_customer_not_found() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_NotFound")
            .Options;

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);

            var result = repository.GetCustomer("non_existent_id");

            Assert.Null(result);
        }
    }

    [Fact]
    public void Can_delete_customer_using_repository() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_Delete")
            .Options;

        var customer = new Customer { Id = "cust_to_delete", Currency = "USD" };

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var customerToDelete = context.Customers.First(c => c.Id == "cust_to_delete");

            repository.DeleteCustomer(customerToDelete);
        }

        using (var context = new SubscriptionContext(options)) {
            var deletedCustomer = context.Customers.FirstOrDefault(c => c.Id == "cust_to_delete");
            Assert.Null(deletedCustomer);
        }
    }

    [Fact]
    public void Can_get_subscription_by_userid_using_repository() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_GetSubscription")
            .Options;

        var userId = Guid.NewGuid();
        var endsAt = DateTime.UtcNow.AddDays(30);

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Customer { Id = userId.ToString(), Currency = "USD" };
            var subscription = new Subscription {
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
            var result = repository.GetSubscriptions(userId);

            Assert.NotNull(result);
            Assert.Equal("sub_1", result.Id);
            Assert.Equal(SubscriptionStatus.Active, result.Status);
        }
    }

    [Fact]
    public void GetSubscriptions_returns_null_when_no_subscription_exists() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_NoSubscription")
            .Options;

        var userId = Guid.NewGuid();

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var customer = new Customer { Id = userId.ToString(), Currency = "USD" };
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            var repository = new CustomerRepository(context);
            var result = repository.GetSubscriptions(userId);

            Assert.Null(result);
        }
    }
    
    [Fact]
    public void GetCustomer_returns_null_when_userId_not_found() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_GetByUserIdNotFound")
            .Options;

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);
            var result = repository.GetCustomer(Guid.NewGuid());

            Assert.Null(result);
        }
    }

    [Fact]
    public void GetCustomer_returns_null_when_customerId_not_found() {
        // Arrange
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "CustomerRepoTest_GetByCustomerIdNotFound")
            .Options;

        // Act & Assert
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new CustomerRepository(context);
            var result = repository.GetCustomer("non_existent_id");

            Assert.Null(result);
        }
    }
}