using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Data.Configuration;

/// <summary>
/// Configures the entity of type <see cref="Artist"/>.
/// </summary>
/// <remarks>This class is used to apply configuration settings to the <see cref="Artist"/> entity type when using
/// Entity Framework Core. It implements the <see cref="IEntityTypeConfiguration{TEntity}"/> interface, allowing for a
/// centralized configuration of the entity's properties and relationships.</remarks>
internal class ArtistConfiguration : IEntityTypeConfiguration<Artist> {
    public void Configure(EntityTypeBuilder<Artist> builder) {
        // Defaults are acceptable.
    }
}