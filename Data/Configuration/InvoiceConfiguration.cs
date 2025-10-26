using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configuration;

/// <summary>
/// Configures the entity of type <see cref="Invoice"/>.
/// </summary>
/// <remarks>This configuration specifies the ownership of the <c>SubTotal</c> property within the <see
/// cref="Invoice"/> entity.</remarks>
internal class InvoiceConfiguration : IEntityTypeConfiguration<Invoice> {
    public void Configure(EntityTypeBuilder<Invoice> builder) {
        builder.OwnsOne(i => i.SubTotal);
    }
}