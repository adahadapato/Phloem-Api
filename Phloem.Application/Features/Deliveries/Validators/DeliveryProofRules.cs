using System.Linq.Expressions;
using FluentValidation;
using Phloem.Domain.Enums;
using Phloem.Domain.ValueObjects;

namespace Phloem.Application.Features.Deliveries.Validators;

/// <summary>The "Delivered" form's rules, shared by food orders and parcels.</summary>
internal static class DeliveryProofRules
{
    /// <summary>Largest photo (phones take big ones; it's shrunk to ≤ 1600 px when saved).</summary>
    public const long MaxPhotoBytes = 10 * 1024 * 1024;

    /// <summary>Photo required and ≤ 10 MB; a known handover; short texts; a name when left with a neighbour.</summary>
    /// <typeparam name="T">The command.</typeparam>
    public static void Apply<T>(AbstractValidator<T> validator,
                                Expression<Func<T, Stream>> photo,
                                Expression<Func<T, long>> photoSize,
                                Expression<Func<T, HandoverMethod>> handover,
                                Expression<Func<T, string?>> receivedBy,
                                Expression<Func<T, string?>> note)
    {
        validator.RuleFor(photo).NotNull().WithMessage("Please take a photo of where you left it.");

        validator.RuleFor(photoSize)
                 .GreaterThan(0).WithMessage("Please take a photo of where you left it.")
                 .LessThanOrEqualTo(MaxPhotoBytes).WithMessage("Photos must be 10 MB or smaller.");

        validator.RuleFor(handover).IsInEnum().WithMessage("Please choose how you handed it over.");

        validator.RuleFor(receivedBy).MaximumLength(ProofOfDelivery.ReceivedByMaxLength);

        var getHandover = handover.Compile();
        validator.RuleFor(receivedBy)
                 .Must(text => !string.IsNullOrWhiteSpace(text))
                 .When(x => getHandover(x) == HandoverMethod.Neighbour)
                 .WithMessage("Please say which neighbour took it, e.g. \"Mrs Ade at No. 14\".");

        validator.RuleFor(note).MaximumLength(ProofOfDelivery.NoteMaxLength);
    }

    /// <summary>Door safety extras: a short PIN, and a location given in full and in range (or not at all).</summary>
    /// <typeparam name="T">The command.</typeparam>
    public static void ApplyDoorSafety<T>(AbstractValidator<T> validator,
                                          Expression<Func<T, string?>> pin,
                                          Expression<Func<T, double?>> latitude,
                                          Expression<Func<T, double?>> longitude,
                                          Expression<Func<T, double?>> accuracy)
    {
        validator.RuleFor(pin).MaximumLength(10).WithMessage("The handover PIN has 4 digits.");
        validator.RuleFor(latitude).InclusiveBetween(-90, 90);
        validator.RuleFor(longitude).InclusiveBetween(-180, 180);
        validator.RuleFor(accuracy).GreaterThanOrEqualTo(0);

        var lat = latitude.Compile();
        var lon = longitude.Compile();
        validator.RuleFor(latitude).NotNull().When(x => lon(x) is not null).WithMessage("Send both parts of the location.");
        validator.RuleFor(longitude).NotNull().When(x => lat(x) is not null).WithMessage("Send both parts of the location.");
    }
}
