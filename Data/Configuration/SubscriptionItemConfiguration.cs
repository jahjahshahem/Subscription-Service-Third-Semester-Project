using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configuration;

/// <summary>
/// Configures the entity type for <see cref="SubscriptionItem"/>.
/// </summary>
/// <remarks>This configuration is managed from the subscription side, and no unique configuration is assumed for
/// the <see cref="SubscriptionItem"/> entity.</remarks>
internal class SubscriptionItemConfiguration : IEntityTypeConfiguration<SubscriptionItem> {
    public void Configure(EntityTypeBuilder<SubscriptionItem> builder) {
        // Handled from Subscription side; no unique config needed.
    }
}