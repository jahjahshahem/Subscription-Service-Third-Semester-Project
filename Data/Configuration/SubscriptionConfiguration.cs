using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configuration;

/// <summary>
/// Configures the entity type for <see cref="Subscription"/>.
/// </summary>
/// <remarks>This configuration sets up the properties and relationships for the <see cref="Subscription"/>
/// entity. It converts the <c>Status</c> property to a string for storage and establishes a one-to-many relationship
/// with <see cref="SubscriptionItem"/> entities, enforcing cascade delete behavior.</remarks>
internal class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription> {
    public void Configure(EntityTypeBuilder<Subscription> builder) {
        builder.Property(s => s.Status)
               .HasConversion<string>();

        builder.HasMany(s => s.SubscriptionItems)
               .WithOne(si => si.Subscription)
               .HasForeignKey(si => si.SubscriptionId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}