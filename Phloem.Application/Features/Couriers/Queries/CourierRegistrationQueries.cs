using MediatR;
using Phloem.Application.Common.Authorization;
using Phloem.Application.Features.Couriers.Common;
using Phloem.Application.Features.Couriers.Dtos;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Rules;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Couriers.Queries;

// ═════════════════════════════ The person's own ═════════════════════════════

/// <summary>"Become a courier": the person's vehicle, documents and where their registration stands.</summary>
public sealed record GetMyCourierRegistrationQuery : IRequest<Result<MyCourierRegistrationDto>>;

/// <summary>Handles <see cref="GetMyCourierRegistrationQuery"/>.</summary>
public sealed class GetMyCourierRegistrationQueryHandler(
    ICurrentUser currentUser,
    IUserProfileRepository profiles,
    ICourierRegistrationRepository registrations,
    ICourierVehicleRepository vehicles,
    CourierDocumentFiles files,
    VehiclePhotos photos)
    : IRequestHandler<GetMyCourierRegistrationQuery, Result<MyCourierRegistrationDto>>
{
    /// <summary>The view (a "Draft" with nothing given when the person hasn't started).</summary>
    public async Task<Result<MyCourierRegistrationDto>> Handle(GetMyCourierRegistrationQuery query, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var profile = await profiles.GetByIdAsync(userId, ct);
        if (profile is null) return UserProfileErrors.NotFound;

        var registration = await registrations.GetByUserIdAsync(userId, ct);
        var vehicle = await vehicles.GetCurrentAsync(userId, ct);
        return await RegistrationMapping.ToMyDtoAsync(registration, profile.Country, vehicle, files, photos, ct);
    }
}

// ═════════════════════════════ Staff: Admin → Couriers ═════════════════════════════

/// <summary>Admin → Couriers: registrations in the person's countries (waiting ones by default, oldest first).</summary>
/// <param name="Status">WaitingForStaff (default), Approved, Rejected or Draft.</param>
/// <param name="Page">1-based page.</param>
/// <param name="PageSize">Items per page.</param>
public sealed record GetCourierRegistrationsQuery(CourierRegistrationStatus? Status, int Page = 1, int PageSize = 20)
    : IRequest<Result<PagedResult<CourierRegistrationSummaryDto>>>;

/// <summary>Handles <see cref="GetCourierRegistrationsQuery"/>.</summary>
public sealed class GetCourierRegistrationsQueryHandler(
    ICurrentUser currentUser,
    ICourierRegistrationRepository registrations,
    ICourierVehicleRepository vehicles,
    IUserProfileRepository profiles)
    : IRequestHandler<GetCourierRegistrationsQuery, Result<PagedResult<CourierRegistrationSummaryDto>>>
{
    /// <summary>One page, with names and each person's current vehicle.</summary>
    public async Task<Result<PagedResult<CourierRegistrationSummaryDto>>> Handle(GetCourierRegistrationsQuery query,
                                                                                CancellationToken ct)
    {
        var page = new PageRequest { Page = query.Page, PageSize = query.PageSize };
        var paged = await registrations.GetForStaffAsync(query.Status, currentUser.CountryLimit(), page, ct);
        var ids = paged.Items.Select(r => r.UserId).Distinct().ToList();
        var names = await profiles.GetFullNamesAsync(ids, ct);

        var items = new List<CourierRegistrationSummaryDto>();
        foreach (var r in paged.Items)
            items.Add(RegistrationMapping.ToSummary(r, names.GetValueOrDefault(r.UserId),
                                                    await vehicles.GetCurrentAsync(r.UserId, ct)));
        return new PagedResult<CourierRegistrationSummaryDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }
}

/// <summary>How many registrations wait for staff in the person's countries (the number next to the menu item).</summary>
public sealed record GetCourierRegistrationCountQuery : IRequest<Result<int>>;

/// <summary>Handles <see cref="GetCourierRegistrationCountQuery"/>.</summary>
public sealed class GetCourierRegistrationCountQueryHandler(ICurrentUser currentUser,
                                                            ICourierRegistrationRepository registrations)
    : IRequestHandler<GetCourierRegistrationCountQuery, Result<int>>
{
    /// <summary>The number waiting.</summary>
    public async Task<Result<int>> Handle(GetCourierRegistrationCountQuery query, CancellationToken ct) =>
        await registrations.CountWaitingAsync(currentUser.CountryLimit(), ct);
}

/// <summary>One registration with the person's details, vehicle (and its AI check), documents and problems. Opening
/// it is audited (ID documents and numbers).</summary>
/// <param name="Id">The registration.</param>
public sealed record GetCourierRegistrationQuery(Guid Id) : IRequest<Result<CourierRegistrationDetailsDto>>;

/// <summary>Handles <see cref="GetCourierRegistrationQuery"/>.</summary>
public sealed class GetCourierRegistrationQueryHandler(
    ICurrentUser currentUser,
    ICourierRegistrationRepository registrations,
    ICourierVehicleRepository vehicles,
    IUserProfileRepository profiles,
    IAccountService accounts,
    CourierDocumentFiles files,
    VehiclePhotos photos,
    IStaffAuditRepository audit,
    IUnitOfWork unitOfWork,
    TimeProvider time)
    : IRequestHandler<GetCourierRegistrationQuery, Result<CourierRegistrationDetailsDto>>
{
    /// <summary>The details; or <see cref="CourierErrors.RegistrationNotFound"/> (also outside the person's countries).</summary>
    public async Task<Result<CourierRegistrationDetailsDto>> Handle(GetCourierRegistrationQuery query,
                                                                   CancellationToken ct)
    {
        var staffId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");

        var r = await registrations.GetByIdAsync(query.Id, ct);
        if (r is null || !currentUser.CoversCountry(r.Country)) return CourierErrors.RegistrationNotFound;

        var vehicle = await vehicles.GetCurrentAsync(r.UserId, ct);
        var profile = await profiles.GetByIdAsync(r.UserId, ct);
        var contact = await accounts.GetContactAsync(r.UserId, ct);

        // Anyone else who gave the same ID / licence number
        var sameNumber = new Dictionary<CourierDocumentType, Guid>();
        foreach (var d in r.Documents.Where(d => d.Number is not null))
            if (await registrations.FindOtherUserWithNumberAsync(d.Type, d.Number!, r.UserId, ct) is { } other)
                sameNumber[d.Type] = other;

        var people = new List<Guid> { r.UserId };
        if (r.DecidedBy is { } decider) people.Add(decider);
        people.AddRange(sameNumber.Values);
        if (vehicle is not null) people.AddRange(VehicleMapping.PeopleIn(vehicle));
        var names = await profiles.GetFullNamesAsync(people.Distinct().ToList(), ct);
        string Name(Guid id) => names.GetValueOrDefault(id, "Unknown user");

        var documents = new List<StaffCourierDocumentDto>();
        foreach (var d in r.Documents.OrderBy(d => d.Type))
            documents.Add(new StaffCourierDocumentDto(
                d.Type, CourierRequirements.DocumentName(d.Type, r.Country),
                d.Number is { } n ? CourierRequirements.ShowNumber(d.Type, r.Country, n) : null,
                await files.LinkAsync(d.File, ct), d.File.ContentType, d.Status, d.RejectionReason, d.UploadedAtUtc,
                sameNumber.TryGetValue(d.Type, out var o) ? new PersonRefDto(o, Name(o)) : null));

        var vehicleDetails = vehicle is null ? null : await VehicleMapping.ToDetailsAsync(vehicle, names, photos, ct);

        var problems = new List<string>();
        if (vehicleDetails is not null) problems.AddRange(vehicleDetails.Problems);
        foreach (var (type, other) in sameNumber)
            problems.Add($"The same {CourierRequirements.DocumentName(type, r.Country)} number was given by " +
                         $"{Name(other)}.");
        foreach (var missing in RegistrationMapping.StillNeeded(r, r.Country, vehicle))
            problems.Add($"Missing: {missing}.");
        var age = profile?.AgeOn(DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime));
        if (age is < 18) problems.Add("Under 18.");

        var summary = RegistrationMapping.ToSummary(r, Name(r.UserId), vehicle);
        audit.Add(StaffAuditEntry.Create(staffId, StaffAction.CourierRegistrationViewed, $"Courier {summary.Name}",
                                         r.Country));
        await unitOfWork.SaveChangesAsync(ct);

        return new CourierRegistrationDetailsDto(
            summary, contact.IsSuccess ? contact.Value.Email : null, contact.IsSuccess ? contact.Value.PhoneNumber : null,
            profile?.DateOfBirth, age, vehicleDetails, documents, problems,
            r.DecidedBy is { } by ? Name(by) : null, r.DecisionNote);
    }
}
