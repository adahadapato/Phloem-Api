using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>ShipmentZoneCharges</c>: a route's door delivery charge per destination zone.</summary>
public sealed class ShipmentZoneChargeConfiguration : EntityConfiguration<ShipmentZoneCharge>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<ShipmentZoneCharge> builder)
    {
        builder.ToTable("ShipmentZoneCharges");

        builder.Property(c => c.ShipmentRouteId).IsRequired();
        builder.Property(c => c.DoorDeliveryCharge).IsRequired().HasMoneyPrecision();

        builder.HasOne<DeliveryZone>()
               .WithMany()
               .HasForeignKey(c => c.DeliveryZoneId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);   // the delete-zone handler removes the charges first

        builder.HasIndex(c => new { c.ShipmentRouteId, c.DeliveryZoneId }).IsUnique();
    }
}
