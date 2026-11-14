using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>ShipmentBoxes</c>: a parcel's box lines, as declared and as measured at the hub.</summary>
public sealed class ShipmentBoxConfiguration : EntityConfiguration<ShipmentBox>
{
    /// <summary>Box sides in cm: decimal(6,1), up to 99999.9.</summary>
    private const int SidePrecision = 6;
    private const int SideScale = 1;

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<ShipmentBox> builder)
    {
        builder.ToTable("ShipmentBoxes");

        builder.Property(b => b.ShipmentId).IsRequired();
        builder.Property(b => b.Kind).IsRequired();
        builder.Property(b => b.Position).IsRequired();
        builder.Property(b => b.WeightKg).IsRequired().HasWeightPrecision();
        builder.Property(b => b.LengthCm).HasPrecision(SidePrecision, SideScale);
        builder.Property(b => b.WidthCm).HasPrecision(SidePrecision, SideScale);
        builder.Property(b => b.HeightCm).HasPrecision(SidePrecision, SideScale);
        builder.Property(b => b.Quantity).IsRequired();

        builder.HasIndex(b => new { b.ShipmentId, b.Kind, b.Position }).IsUnique();
    }
}
