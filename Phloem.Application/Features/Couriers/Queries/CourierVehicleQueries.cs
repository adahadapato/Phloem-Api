using MediatR;
using Phloem.Application.Common.Authorization;
using Phloem.Application.Features.Couriers.Common;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Couriers.Queries;

// ═════════════════════════════ The courier's own ═════════════════════════════

/// <summary>"My vehicle": the signed-in person's current vehicle details, or null when they haven't sent any.</summary>
public sealed record GetMyVehicleQuery : IRequest<Result<MyVehicleDto?>>;

/// <summary>Handles <see cref="GetMyVehicleQuery"/>.</summary>
public sealed class GetMyVehicleQueryHandler(ICurrentUser currentUser, ICourierVehicleRepository vehicles,
                                             VehiclePhotos photos)
    : IRequestHandler<GetMyVehicleQuery, Result<MyVehicleDto?>>
{
    /// <summary>The current details with short-lived photo links.</summary>
    public async Task<Result<MyVehicleDto?>> Handle(GetMyVehicleQuery query, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var vehicle = await vehicles.GetCurrentAsync(userId, ct);
        return vehicle is null ? Result.Success<MyVehicleDto?>(null) : await VehicleMapping.ToMyDtoAsync(vehicle, photos, ct);
    }
}

// ═════════════════════════════ Staff: Admin → Couriers ═════════════════════════════

/// <summary>Admin → Couriers: current vehicle details in the person's countries (waiting ones first, oldest first).</summary>
/// <param name="Status">Waiting (default), Approved or Rejected.</param>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">Items per page.</param>
public sealed record GetCourierVehiclesQuery(VehicleCheckStatus? Status, int Page = 1, int PageSize = 20)
    : IRequest<Result<PagedResult<CourierVehicleSummaryDto>>>;

/// <summary>Handles <see cref="GetCourierVehiclesQuery"/>.</summary>
public sealed class GetCourierVehiclesQueryHandler(ICurrentUser currentUser, ICourierVehicleRepository vehicles,
                                                   IUserProfileRepository profiles)
    : IRequestHandler<GetCourierVehiclesQuery, Result<PagedResult<CourierVehicleSummaryDto>>>
{
    /// <summary>One page, with each courier's name.</summary>
    public async Task<Result<PagedResult<CourierVehicleSummaryDto>>> Handle(GetCourierVehiclesQuery query,
                                                                           CancellationToken ct)
    {
        var page = new PageRequest { Page = query.Page, PageSize = query.PageSize };
        var paged = await vehicles.GetForStaffAsync(query.Status, currentUser.CountryLimit(), page, ct);
        var names = await profiles.GetFullNamesAsync(paged.Items.Select(v => v.UserId).Distinct().ToList(), ct);

        var items = paged.Items.Select(v => VehicleMapping.ToSummary(v, names.GetValueOrDefault(v.UserId))).ToList();
        return new PagedResult<CourierVehicleSummaryDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }
}

/// <summary>How many vehicle details wait for staff in the person's countries (the number next to the menu item).</summary>
public sealed record GetCourierVehicleCountQuery : IRequest<Result<int>>;

/// <summary>Handles <see cref="GetCourierVehicleCountQuery"/>.</summary>
public sealed class GetCourierVehicleCountQueryHandler(ICurrentUser currentUser, ICourierVehicleRepository vehicles)
    : IRequestHandler<GetCourierVehicleCountQuery, Result<int>>
{
    /// <summary>The number waiting.</summary>
    public async Task<Result<int>> Handle(GetCourierVehicleCountQuery query, CancellationToken ct) =>
        await vehicles.CountWaitingAsync(currentUser.CountryLimit(), ct);
}

/// <summary>One courier's vehicle details with photos and the check's findings. Opening it is audited (it shows a
/// number plate and photos).</summary>
/// <param name="Id">The vehicle details.</param>
public sealed record GetCourierVehicleQuery(Guid Id) : IRequest<Result<CourierVehicleDetailsDto>>;

/// <summary>Handles <see cref="GetCourierVehicleQuery"/>.</summary>
public sealed class GetCourierVehicleQueryHandler(
    ICurrentUser currentUser,
    ICourierVehicleRepository vehicles,
    IUserProfileRepository profiles,
    VehiclePhotos photos,
    IStaffAuditRepository audit,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetCourierVehicleQuery, Result<CourierVehicleDetailsDto>>
{
    /// <summary>The details; or <see cref="CourierErrors.VehicleNotFound"/> (also outside the person's countries).</summary>
    public async Task<Result<CourierVehicleDetailsDto>> Handle(GetCourierVehicleQuery query, CancellationToken ct)
    {
        var staffId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");

        var v = await vehicles.GetByIdAsync(query.Id, ct);
        if (v is null || !currentUser.CoversCountry(v.Country)) return CourierErrors.VehicleNotFound;

        var ids = new[] { v.UserId, v.PhotoAlsoUsedBy, v.RegistrationAlsoUsedBy, v.DecidedBy }
                  .OfType<Guid>().Distinct().ToList();
        var names = await profiles.GetFullNamesAsync(ids, ct);
        string? Name(Guid? id) => id is { } x ? names.GetValueOrDefault(x, "Unknown user") : null;
        PersonRefDto? Person(Guid? id) => id is { } x ? new PersonRefDto(x, Name(x)!) : null;

        var summary = VehicleMapping.ToSummary(v, Name(v.UserId));
        audit.Add(StaffAuditEntry.Create(staffId, StaffAction.CourierVehicleViewed,
                                         $"Vehicle of {summary.CourierName}: {summary.MobilityName}", v.Country));
        await unitOfWork.SaveChangesAsync(ct);

        return new CourierVehicleDetailsDto(
            summary, v.Make, v.Colour,
            await photos.LinkAsync(v.FrontPhoto, ct), await photos.LinkAsync(v.SidePhoto, ct),
            v.AiVehicleType, v.AiPlateText, v.TypeMatches, v.PlateMatches, v.LooksLikeRealPhoto, v.AiReason, v.AiCallId,
            VehicleWording.ProblemsForStaff(v, Name(v.PhotoAlsoUsedBy), Name(v.RegistrationAlsoUsedBy)),
            Person(v.PhotoAlsoUsedBy), Person(v.RegistrationAlsoUsedBy),
            Name(v.DecidedBy), v.DecidedAtUtc, v.StaffNote);
    }
}
