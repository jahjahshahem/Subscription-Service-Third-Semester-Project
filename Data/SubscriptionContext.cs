using Data.Configuration;
using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Data;

/// <summary>
/// Represents the database context for managing subscription-related entities.
/// </summary>
/// <remarks>This context provides access to the database tables for customers, artists, subscriptions, 
/// subscription items, and invoices. It is used to perform CRUD operations on these entities  within a subscription
/// management system.</remarks>
public class SubscriptionContext : DbContext {
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Artist> Artists { get; set; }

    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<SubscriptionItem> SubscriptionItems { get; set; }
    public DbSet<Invoice> Invoices { get; set; }

    public SubscriptionContext(DbContextOptions<SubscriptionContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.ApplyConfiguration(new CustomerConfiguration());
        modelBuilder.ApplyConfiguration(new ArtistConfiguration());
        modelBuilder.ApplyConfiguration(new SubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new SubscriptionItemConfiguration());
        modelBuilder.ApplyConfiguration(new InvoiceConfiguration());

        base.OnModelCreating(modelBuilder);
    }
}
