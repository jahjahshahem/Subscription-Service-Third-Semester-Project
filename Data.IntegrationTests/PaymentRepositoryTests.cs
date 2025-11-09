using Common.DTOs;
using Data.Entities;
using Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Data.IntegrationTests;

public class PaymentRepositoryTests {
    [Fact]
    public void Can_retrieve_existing_subscription() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentRepoTestDb_GetSubscription")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var subscription = new Subscription { 
                Id = "sub_123", 
                CustomerId = "cust_1", 
                Status = SubscriptionStatus.Active
            };
            context.Subscriptions.Add(subscription);
            context.SaveChanges();
        }

        // Act & Assert.
        // Use a new context instance to ensure the entity is retrieved from the database.
        using (var context = new SubscriptionContext(options)) {
            var repository = new PaymentRepository(context);
            var savedSubscription = repository.GetSubscription("sub_123");

            Assert.NotNull(savedSubscription);
            Assert.Equal("sub_123", savedSubscription.Id);
            Assert.Equal("cust_1", savedSubscription.CustomerId);
            Assert.Equal(SubscriptionStatus.Active, savedSubscription.Status);
        }
    }

    [Fact]
    public void GetSubscription_returns_null_for_nonexistent_subscription() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentRepoTestDb_GetSubscriptionNull")
            .Options;

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new PaymentRepository(context);
            var result = repository.GetSubscription("non_existent_id");

            Assert.Null(result);
        }
    }

    [Fact]
    public void Can_create_new_subscription() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentRepoTestDb_CreateSubscription")
            .Options;

        var subscription = new Subscription { 
            Id = "sub_new", 
            CustomerId = "cust_1", 
            Status = SubscriptionStatus.Active
        };

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var repository = new PaymentRepository(context);
            repository.UpdateSubscription(subscription);
        }

        // Use a new context instance to ensure the entity is retrieved from the database.
        using (var context = new SubscriptionContext(options)) {
            var savedSubscription = context.Subscriptions.FirstOrDefault(s => s.Id == "sub_new");

            Assert.NotNull(savedSubscription);
            Assert.Equal("sub_new", savedSubscription.Id);
            Assert.Equal("cust_1", savedSubscription.CustomerId);
            Assert.Equal(SubscriptionStatus.Active, savedSubscription.Status);
        }
    }

    [Fact]
    public void Can_update_existing_subscription() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentRepoTestDb_UpdateSubscription")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var subscription = new Subscription { 
                Id = "sub_123", 
                CustomerId = "cust_1", 
                Status = SubscriptionStatus.Active,
                EndsAt = null
            };
            context.Subscriptions.Add(subscription);
            context.SaveChanges();
        }

        var updatedSubscription = new Subscription { 
            Id = "sub_123", 
            CustomerId = "cust_1", 
            Status = SubscriptionStatus.Canceled,
            EndsAt = DateTime.UtcNow.AddDays(30)
        };

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var repository = new PaymentRepository(context);
            repository.UpdateSubscription(updatedSubscription);
        }

        // Use a new context instance to ensure the entity is retrieved from the database.
        using (var context = new SubscriptionContext(options)) {
            var savedSubscription = context.Subscriptions.FirstOrDefault(s => s.Id == "sub_123");

            Assert.NotNull(savedSubscription);
            Assert.Equal("sub_123", savedSubscription.Id);
            Assert.Equal(SubscriptionStatus.Canceled, savedSubscription.Status);
            Assert.NotNull(savedSubscription.EndsAt);
        }
    }
}