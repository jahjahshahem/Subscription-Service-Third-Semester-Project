using Common.DTOs;
using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data.IntegrationTests;

public class SubscriptionContextTests {
    [Fact]
    public void Can_add_and_retrieve_customer() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "SubscriptionTestDb_Customer")
            .Options;

        // Use a 'using' statement to ensure the context is disposed.
        using (var context = new SubscriptionContext(options)) {
            // The database is created in memory when the context is initialized.
            context.Database.EnsureCreated();

            var customer = new Customer { Id = "cust_1", Currency = "USD" };
            context.Customers.Add(customer);
            context.SaveChanges();
        }

        // Act & Assert.
        // Use a new context instance to ensure the entity is retrieved from the database.
        using (var context = new SubscriptionContext(options)) {
            var savedCustomer = context.Customers.FirstOrDefault(c => c.Id == "cust_1");

            Assert.NotNull(savedCustomer);
            Assert.Equal("cust_1", savedCustomer.Id);
            Assert.Equal("USD", savedCustomer.Currency);
        }
    }

    [Fact]
    public void Can_add_and_retrieve_artist() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "SubscriptionTestDb_Artist")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var artist = new Artist { Id = "art_1", Currency = "DKK" };
            context.Artists.Add(artist);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var savedArtist = context.Artists.FirstOrDefault(a => a.Id == "art_1");

            Assert.NotNull(savedArtist);
            Assert.Equal("art_1", savedArtist.Id);
            Assert.Equal("DKK", savedArtist.Currency);
        }
    }

    [Fact]
    public void Can_add_and_retrieve_subscription() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "SubscriptionTestDb_Subscription")
            .Options;
        var endsAt = DateTime.UtcNow.AddDays(30);

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var subscription = new Subscription { Id = "sub_1", Status = SubscriptionStatus.Active, CustomerId = "cust_1", EndsAt = endsAt };
            context.Subscriptions.Add(subscription);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var savedSubscription = context.Subscriptions.FirstOrDefault(s => s.Id == "sub_1");

            Assert.NotNull(savedSubscription);
            Assert.Equal("sub_1", savedSubscription.Id);
            Assert.Equal(SubscriptionStatus.Active, savedSubscription.Status);
            Assert.Equal(endsAt, savedSubscription.EndsAt);
        }
    }

    [Fact]
    public void Can_add_and_retrieve_subscription_item() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "SubscriptionTestDb_SubscriptionItem")
            .Options;

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var item = new SubscriptionItem { Id = "item_1", PriceId = "price_1", Quantity = 2, SubscriptionId = "sub_1" };
            context.SubscriptionItems.Add(item);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var savedItem = context.SubscriptionItems.FirstOrDefault(i => i.Id == "item_1");

            Assert.NotNull(savedItem);
            Assert.Equal("item_1", savedItem.Id);
            Assert.Equal("price_1", savedItem.PriceId);
            Assert.Equal(2, savedItem.Quantity);
        }
    }

    [Fact]
    public void Can_add_and_retrieve_invoice() {
        // Arrange.
        var options = new DbContextOptionsBuilder<SubscriptionContext>()
            .UseInMemoryDatabase(databaseName: "SubscriptionTestDb_Invoice")
            .Options;
        var periodEnd = DateTime.UtcNow.AddDays(30);

        using (var context = new SubscriptionContext(options)) {
            context.Database.EnsureCreated();
            var invoice = new Invoice {
                Id = "inv_1",
                IsPaid = false,
                PeriodEnd = periodEnd,
                SubTotal = new SubTotal { Amount = 1500, CurrencyCode = "USD", VatAmount = 300 },
                CustomerId = "cust_1"
            };
            context.Invoices.Add(invoice);
            context.SaveChanges();
        }

        // Act & Assert.
        using (var context = new SubscriptionContext(options)) {
            var savedInvoice = context.Invoices.FirstOrDefault(i => i.Id == "inv_1");

            Assert.NotNull(savedInvoice);
            Assert.Equal("inv_1", savedInvoice.Id);
            Assert.False(savedInvoice.IsPaid);
            Assert.Equal(periodEnd, savedInvoice.PeriodEnd);
            Assert.NotNull(savedInvoice.SubTotal);
            Assert.Equal(1500, savedInvoice.SubTotal.Amount);
        }
    }
}