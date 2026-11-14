namespace Phloem.Application.Features.Shipments.Validators;

/// <summary>A box line weighed and measured at the hub: length, width and height are required.</summary>
public sealed class MeasuredParcelBoxInputValidator() : ParcelBoxRules(requireSize: true);
