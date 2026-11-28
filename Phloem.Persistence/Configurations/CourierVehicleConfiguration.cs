using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;
using Phloem.Persistence.Mappings;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>CourierVehicles</c>: every set of vehicle details a courier sent (newer ones replace older ones,
/// which are kept for the record).</summary>
/// <remarks>Indexes serve "my current details" (user, status), the staff list (status, country), and the duplicate
/// checks (photo hashes, registration number).</remarks>
public sealed class CourierVehicleConfiguration : EntityConfiguration<CourierVehicle>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CourierVehicle> builder)
    {
        builder.ToTable("CourierVehicles");

        builder.Property(v => v.UserId).IsRequired();
        builder.Property(v => v.Country).IsRequired();
        builder.Property(v => v.Mobility).IsRequired();
        builder.Property(v => v.RegistrationNumber).HasMaxLength(CourierVehicle.RegistrationMaxLength);
        builder.Property(v => v.Make).HasMaxLength(CourierVehicle.MakeMaxLength);
        builder.Property(v => v.Colour).HasMaxLength(CourierVehicle.ColourMaxLength);
        builder.Property(v => v.SubmittedAtUtc).IsRequired();
        builder.Property(v => v.Status).IsRequired();
        builder.Property(v => v.AiFinding).IsRequired();
        builder.Property(v => v.AiVehicleType).HasMaxLength(CourierVehicle.LabelMaxLength);
        builder.Property(v => v.AiPlateText).HasMaxLength(CourierVehicle.LabelMaxLength);
        builder.Property(v => v.TypeMatches);
        builder.Property(v => v.PlateMatches);
        builder.Property(v => v.LooksLikeRealPhoto);
        builder.Property(v => v.AiReason).HasMaxLength(CourierVehicle.ReasonMaxLength);
        builder.Property(v => v.AiCallId);
        builder.Property(v => v.PhotoAlsoUsedBy);
        builder.Property(v => v.RegistrationAlsoUsedBy);
        builder.Property(v => v.DecidedBy);
        builder.Property(v => v.DecidedAtUtc);
        builder.Property(v => v.StaffNote).HasMaxLength(CourierVehicle.ReasonMaxLength);

        builder.OwnsOne(v => v.FrontPhoto, photo =>
        {
            photo.MapImageFile();
            photo.HasIndex(p => p.Hash);
        });
        builder.OwnsOne(v => v.SidePhoto, photo =>
        {
            photo.MapImageFile();
            photo.HasIndex(p => p.Hash);
        });

        builder.HasIndex(v => new { v.UserId, v.Status });
        builder.HasIndex(v => new { v.Status, v.Country, v.SubmittedAtUtc });
        builder.HasIndex(v => new { v.RegistrationNumber, v.Status });
    }
}
