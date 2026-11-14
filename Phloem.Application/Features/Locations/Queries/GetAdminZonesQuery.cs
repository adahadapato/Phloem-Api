using MediatR;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Enums;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Admin → Zones: a country's zones and which states are in each.</summary>
/// <param name="Country">The country.</param>
public sealed record GetAdminZonesQuery(Country Country) : IRequest<Result<AdminZonesDto>>;
