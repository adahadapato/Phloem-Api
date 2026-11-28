using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;
using Phloem.Persistence.Mappings;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>CourierConcerns</c>: "This isn't my courier" alerts.</summary>
public sealed class CourierConcernConfiguration : EntityConfiguration<CourierConcern>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CourierConcern> builder)
    {
        builder.ToTable("CourierConcerns");

        builder.Property(c => c.Kind).IsRequired();
        builder.Property(c => c.Reference).IsRequired().HasMaxLength(CourierConcern.ReferenceMaxLength);
        builder.Property(c => c.RaisedBy).IsRequired();
        builder.Property(c => c.CourierId);
        builder.Property(c => c.CourierName).HasMaxLength(ProofOfDeliveryMapping.CourierNameMaxLength);
        builder.Property(c => c.Country).IsRequired();
        builder.Property(c => c.Note).HasMaxLength(CourierConcern.NoteMaxLength);
        builder.Property(c => c.RaisedAtUtc).IsRequired();
        builder.Property(c => c.IsClosed).IsRequired();
        builder.Property(c => c.ClosedBy);
        builder.Property(c => c.ClosedAtUtc);
        builder.Property(c => c.StaffNote).HasMaxLength(CourierConcern.NoteMaxLength);

        builder.HasIndex(c => new { c.IsClosed, c.Country, c.RaisedAtUtc });
        builder.HasIndex(c => c.Reference);
    }
}
