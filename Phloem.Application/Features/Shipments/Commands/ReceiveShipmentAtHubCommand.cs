using MediatR;
using Phloem.Application.Features.Shipments.Dtos;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Shipments.Commands;

/// <summary>
/// Staff at the hub: the parcel was dropped off (or collected from the sender) and every box was weighed and measured.
/// Sets the FINAL price and transit days, then emails the sender to pay. Returns the final price for the counter screen.
/// </summary>
/// <param name="TrackingNumber">The tracking number.</param>
/// <param name="WeighedWeightKg">OLDER APPS ONLY: one total weight (no sizes). Ignored when <paramref name="Boxes"/> are given.</param>
/// <param name="Boxes">Each box as measured: weight of one box, length, width, height (required), quantity.</param>
public sealed record ReceiveShipmentAtHubCommand(
    string TrackingNumber,
    decimal? WeighedWeightKg,
    IReadOnlyList<ParcelBoxInputDto>? Boxes = null) : IRequest<Result<decimal>>;
