using Common.DTOs;
using Data.Entities;
using Data.Repositories;
using Data.Service;
using Microsoft.EntityFrameworkCore;

namespace Data.IntegrationTests;

public class PaymentServiceTests {
    [Fact]
    public void Can_retrieve_existing_subscription() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentServiceTestDb_GetSubscription")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var customer = new Customer { 
                Id = "cust_1", 
                Currency = "USD" 
            };
            var subscription = new Subscription { 
                Id = "sub_123", 
                CustomerId = "cust_1", 
                Status = SubscriptionStatus.Active
            };
            context.Customers.Add(customer);
            context.Subscriptions.Add(subscription);
            context.SaveChanges();
        }

        // Act & Assert.
        // Use a new context instance to ensure the entity is retrieved from the database.
        using (var context = new SubscriptionContext(options)) {
            var paymentRepository = new PaymentRepository(context);
            var customerRepository = new CustomerRepository(context);
            var service = new PaymentService(context, paymentRepository, customerRepository);
            var savedSubscription = service.GetSubscription("sub_123");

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
            .UseInMemoryDatabase(databaseName: "PaymentServiceTestDb_GetSubscriptionNull")
            .Options;

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var paymentRepository = new PaymentRepository(context);
            var customerRepository = new CustomerRepository(context);
            var service = new PaymentService(context, paymentRepository, customerRepository);
            var result = service.GetSubscription("non_existent_id");

            Assert.Null(result);
        }
    }

    [Fact]
    public void Can_update_existing_subscription() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentServiceTestDb_UpdateSubscription")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var customer = new Customer { 
                Id = "cust_1", 
                Currency = "USD" 
            };
            var subscription = new Subscription { 
                Id = "sub_123", 
                CustomerId = "cust_1", 
                Status = SubscriptionStatus.Active,
                EndsAt = null
            };
            context.Customers.Add(customer);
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
            var paymentRepository = new PaymentRepository(context);
            var customerRepository = new CustomerRepository(context);
            var service = new PaymentService(context, paymentRepository, customerRepository);
            service.UpdateSubscription(updatedSubscription);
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

    [Fact]
    public void Can_retrieve_invoices_with_time_interval() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentServiceTestDb_GetInvoices")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var customer = new Customer { 
                Id = "cust_1", 
                Currency = "USD" 
            };
            var invoice = new Invoice { 
                Id = "inv_1", 
                CustomerId = "cust_1",
                PeriodEnd = DateTime.UtcNow.AddDays(-10),
                IsPaid = true
            };
            context.Customers.Add(customer);
            context.Invoices.Add(invoice);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var paymentRepository = new PaymentRepository(context);
            var customerRepository = new CustomerRepository(context);
            var service = new PaymentService(context, paymentRepository, customerRepository);
            var invoices = service.GetInvoices(TimeSpan.FromDays(30));

            Assert.NotNull(invoices);
            Assert.Single(invoices);
            Assert.Equal("inv_1", invoices.First().Id);
        }
    }

    [Fact]
    public void GetCheckoutSession_throws_not_implemented() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentServiceTestDb_CheckoutSession")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var customer = new Customer { 
                Id = "cust_1", 
                Currency = "USD" 
            };
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var paymentRepository = new PaymentRepository(context);
            var customerRepository = new CustomerRepository(context);
            var service = new PaymentService(context, paymentRepository, customerRepository);
            
            var request = new CreateCheckoutSessionRequest {
                SubscriptionType = "premium",
                Recurrence = "monthly",
                ReturnUrl = "https://example.com"
            };

            Assert.Throws<NotImplementedException>(() => 
                service.GetCheckoutSession("cust_1", request));
        }
    }

    [Fact]
    public void GetBillingPortal_throws_not_implemented() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentServiceTestDb_BillingPortal")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var customer = new Customer { 
                Id = "cust_1", 
                Currency = "USD" 
            };
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var paymentRepository = new PaymentRepository(context);
            var customerRepository = new CustomerRepository(context);
            var service = new PaymentService(context, paymentRepository, customerRepository);

            Assert.Throws<NotImplementedException>(() => 
                service.GetBillingPortal("cust_1", "https://example.com"));
        }
    }

    [Fact]
    public void RefundInvoice_throws_not_implemented() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "PaymentServiceTestDb_RefundInvoice")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();

            var customer = new Customer { 
                Id = "cust_1", 
                Currency = "USD" 
            };
            var invoice = new Invoice { 
                Id = "inv_1", 
                CustomerId = "cust_1",
                IsPaid = true
            };
            context.Customers.Add(customer);
            context.Invoices.Add(invoice);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var paymentRepository = new PaymentRepository(context);
            var customerRepository = new CustomerRepository(context);
            var service = new PaymentService(context, paymentRepository, customerRepository);

            Assert.Throws<NotImplementedException>(() => 
                service.RefundInvoice("inv_1"));
        }
    }
}