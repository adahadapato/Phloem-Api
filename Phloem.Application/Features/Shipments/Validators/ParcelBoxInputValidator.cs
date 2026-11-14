namespace Phloem.Application.Features.Shipments.Validators;

/// <summary>A box line when quoting or booking: the size is optional (all three sides or none).</summary>
public sealed class ParcelBoxInputValidator() : ParcelBoxRules(requireSize: false);
