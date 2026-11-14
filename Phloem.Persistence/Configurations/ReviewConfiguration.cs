using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>Reviews</c>: one review per delivered order or parcel.</summary>
/// <remarks>
/// <para>The filtered unique indexes are the database's guarantee of "one review each" (the handler checks first).</para>
/// <para><c>OrderId</c>, <c>ShipmentId</c>, <c>VendorId</c> and <c>AuthorId</c> aren't foreign keys: a review stays
/// (with its snapshot name and place) even if the order or account is later deleted.</para>
/// </remarks>
public sealed class ReviewConfiguration : EntityConfiguration<Review>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews", t => t.HasCheckConstraint("CK_Reviews_Stars", "[Stars] BETWEEN 1 AND 5"));

        builder.Property(r => r.Kind).IsRequired();
        builder.Property(r => r.AuthorId).IsRequired();
        builder.Property(r => r.Country).IsRequired();
        builder.Property(r => r.Stars).IsRequired();
        builder.Property(r => r.Comment).HasMaxLength(Review.CommentMaxLength);
        builder.Property(r => r.ShowPublicly).IsRequired();
        builder.Property(r => r.DisplayName).IsRequired().HasMaxLength(Review.DisplayNameMaxLength);
        builder.Property(r => r.PlaceText).IsRequired().HasMaxLength(Review.PlaceTextMaxLength);
        builder.Property(r => r.Status).IsRequired();
        builder.Property(r => r.StaffNote).HasMaxLength(Review.StaffNoteMaxLength);
        builder.Ignore(r => r.IsPublic);

        builder.HasIndex(r => r.OrderId).IsUnique().HasFilter("[OrderId] IS NOT NULL");
        builder.HasIndex(r => r.ShipmentId).IsUnique().HasFilter("[ShipmentId] IS NOT NULL");
        builder.HasIndex(r => new { r.Status, r.Kind, r.PublishedAtUtc });
        builder.HasIndex(r => new { r.VendorId, r.Status, r.PublishedAtUtc });
    }
}
