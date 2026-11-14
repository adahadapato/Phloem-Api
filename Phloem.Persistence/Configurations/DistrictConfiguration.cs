using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>Districts</c>: LGAs (Nigeria) / districts (Ghana). Seeded.</summary>
public sealed class DistrictConfiguration : EntityConfiguration<District>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<District> builder)
    {
        builder.ToTable("Districts");

        builder.Property(d => d.Name).IsRequired().HasMaxLength(District.NameMaxLength);

        builder.HasOne<Region>()
               .WithMany()
               .HasForeignKey(d => d.RegionId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(d => new { d.RegionId, d.Name }).IsUnique();
    }
}
