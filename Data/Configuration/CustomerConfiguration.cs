using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configuration;

/// <summary>
/// Configures the entity of type <see cref="Customer"/>.
/// </summary>
/// <remarks>This configuration establishes the relationships between the <see cref="Customer"/> entity and its
/// related entities, such as <see cref="Subscription"/> and <see cref="Invoice"/>. It sets up a one-to-one relationship
/// with <see cref="Subscription"/> and a one-to-many relationship with <see cref="Invoice"/>.</remarks>
internal class CustomerConfiguration : IEntityTypeConfiguration<Customer> {
    public void Configure(EntityTypeBuilder<Customer> builder) {
        builder.HasOne(c => c.Subscription)
               .WithOne(s => s.Customer)
               .HasForeignKey<Subscription>(s => s.CustomerId);

        builder.HasMany(c => c.Invoices)
               .WithOne(i => i.Customer)
               .HasForeignKey(i => i.CustomerId);
    }
}