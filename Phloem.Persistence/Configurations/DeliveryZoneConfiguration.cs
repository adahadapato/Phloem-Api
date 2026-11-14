using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>DeliveryZones</c>: groups of states that cost the same to deliver to the door.</summary>
public sealed class DeliveryZoneConfiguration : EntityConfiguration<DeliveryZone>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<DeliveryZone> builder)
    {
        builder.ToTable("DeliveryZones");

        builder.Property(z => z.Country).IsRequired();
        builder.Property(z => z.Name).IsRequired().HasMaxLength(DeliveryZone.NameMaxLength);
        builder.Property(z => z.SortOrder).IsRequired();

        builder.HasIndex(z => new { z.Country, z.Name }).IsUnique();
    }
}
