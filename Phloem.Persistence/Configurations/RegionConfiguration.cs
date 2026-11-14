using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>Regions</c>: states (Nigeria) / regions (Ghana). Seeded.</summary>
public sealed class RegionConfiguration : EntityConfiguration<Region>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("Regions");

        builder.Property(r => r.Country).IsRequired();
        builder.Property(r => r.Name).IsRequired().HasMaxLength(Region.NameMaxLength);
        builder.Property(r => r.Code).IsRequired().HasMaxLength(Region.CodeMaxLength);

        // A zone with states in it can't be deleted (the handler checks first; the database is the final guard)
        builder.HasOne<DeliveryZone>()
               .WithMany()
               .HasForeignKey(r => r.DeliveryZoneId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(r => new { r.Country, r.Code }).IsUnique();
        builder.HasIndex(r => new { r.Country, r.Name }).IsUnique();
    }
}
