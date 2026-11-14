using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>Towns</c>: towns and areas people type, each linked to its LGA.</summary>
public sealed class TownConfiguration : EntityConfiguration<Town>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Town> builder)
    {
        builder.ToTable("Towns");

        builder.Property(t => t.Country).IsRequired();
        builder.Property(t => t.RegionId).IsRequired();
        builder.Property(t => t.Name).IsRequired().HasMaxLength(Town.NameMaxLength);
        builder.Property(t => t.SearchName).IsRequired().HasMaxLength(Town.NameMaxLength);
        builder.Property(t => t.Source).IsRequired();
        builder.Property(t => t.IsVerified).IsRequired();

        builder.HasOne<District>()
               .WithMany()
               .HasForeignKey(t => t.DistrictId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.DistrictId, t.SearchName }).IsUnique();   // one "Lekki" per LGA
        builder.HasIndex(t => new { t.RegionId, t.SearchName });                 // "is this town known in Lagos?"
        builder.HasIndex(t => new { t.Country, t.SearchName });                  // suggestions as people type
        builder.HasIndex(t => new { t.IsVerified, t.CreatedAt });                // Admin → Towns to check
    }
}
