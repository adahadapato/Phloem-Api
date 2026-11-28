using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Phloem.Domain.Entities;
using Phloem.Domain.ValueObjects;

namespace Phloem.Persistence.Configurations;

/// <summary>Table <c>CourierRegistrations</c>: one per person; its documents are in <c>CourierDocuments</c>
/// (configured here, through the private <c>_documents</c> field).</summary>
public sealed class CourierRegistrationConfiguration : EntityConfiguration<CourierRegistration>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CourierRegistration> builder)
    {
        builder.ToTable("CourierRegistrations");

        builder.Property(r => r.UserId).IsRequired();
        builder.Property(r => r.Country).IsRequired();
        builder.Property(r => r.Status).IsRequired();
        builder.Property(r => r.SubmittedAtUtc);
        builder.Property(r => r.DecidedBy);
        builder.Property(r => r.DecidedAtUtc);
        builder.Property(r => r.DecisionNote).HasMaxLength(CourierRegistration.NoteMaxLength);

        builder.HasMany(r => r.Documents)
               .WithOne()
               .HasForeignKey(d => d.RegistrationId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(r => r.Documents)
               .HasField("_documents")
               .UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(r => r.UserId).IsUnique();                          // one per person
        builder.HasIndex(r => new { r.Status, r.Country, r.SubmittedAtUtc }); // Admin → Couriers
    }
}

/// <summary>Table <c>CourierDocuments</c>: a courier's passport photo, ID and licence, with the file's details as
/// columns. Child of <see cref="CourierRegistration"/>.</summary>
/// <remarks>One per type per registration (unique index); a new upload replaces the old row in the same save.</remarks>
public sealed class CourierDocumentConfiguration : EntityConfiguration<CourierDocument>
{
    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CourierDocument> builder)
    {
        builder.ToTable("CourierDocuments");

        builder.Property(d => d.RegistrationId).IsRequired();
        builder.Property(d => d.Type).IsRequired();
        builder.Property(d => d.Number).HasMaxLength(CourierDocument.NumberMaxLength);
        builder.Property(d => d.UploadedAtUtc).IsRequired();
        builder.Property(d => d.Status).IsRequired();
        builder.Property(d => d.RejectionReason).HasMaxLength(CourierDocument.ReasonMaxLength);
        builder.Property(d => d.ReviewedBy);
        builder.Property(d => d.ReviewedAtUtc);

        builder.OwnsOne(d => d.File, file =>
        {
            file.Property(f => f.Path).IsRequired().HasMaxLength(DocumentFile.PathMaxLength);
            file.Property(f => f.OriginalFileName).IsRequired().HasMaxLength(DocumentFile.OriginalFileNameMaxLength);
            file.Property(f => f.ContentType).IsRequired().HasMaxLength(DocumentFile.ContentTypeMaxLength);
            file.Property(f => f.FileSizeBytes).IsRequired();
            file.Property(f => f.Hash).IsRequired().HasMaxLength(DocumentFile.HashMaxLength);
        });
        builder.Navigation(d => d.File).IsRequired();

        builder.HasIndex(d => new { d.RegistrationId, d.Type }).IsUnique();   // one per type
        builder.HasIndex(d => new { d.Type, d.Number });                       // "same NIN given by someone else?"
    }
}
