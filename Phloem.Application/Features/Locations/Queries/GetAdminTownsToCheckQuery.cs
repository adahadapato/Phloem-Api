using MediatR;
using Phloem.Application.Features.Locations.Dtos;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Locations.Queries;

/// <summary>Admin → Zones → "Towns to check": towns customers added (AI-suggested LGA), newest first.</summary>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">1–100.</param>
public sealed record GetAdminTownsToCheckQuery(int Page = 1, int PageSize = 25) : IRequest<Result<PagedResult<AdminTownDto>>>;
