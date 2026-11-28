using System.Net;
using MediatR;
using Microsoft.Extensions.Logging;
using Phloem.Application.Common.Authorization;
using Phloem.Application.Features.Deliveries.Common;
using Phloem.Domain.Entities;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;
using Phloem.Domain.Shared.Errors;
using Phloem.Domain.Shared.Results;

namespace Phloem.Application.Features.Deliveries;

// ═════════════════════════════ DTOs ═════════════════════════════

/// <summary>What the customer is told after "This isn't my courier".</summary>
/// <param name="Message">What to do now.</param>
/// <param name="EmergencyNumber">999 (UK) or 112 (Nigeria, Ghana).</param>
public sealed record CourierConcernRaisedDto(string Message, string EmergencyNumber);

/// <summary>One alert on Admin → Couriers → Alerts.</summary>
public sealed record CourierConcernDto(
    Guid Id,
    CourierConcernKind Kind,
    string Reference,
    Country Country,
    string RaisedByName,
    string? RaisedByPhone,
    string? CourierName,
    string? Note,
    DateTime RaisedAtUtc,
    bool IsClosed,
    string? ClosedByName,
    DateTime? ClosedAtUtc,
    string? StaffNote);

// ═════════════════════════════ Customer: "This isn't my courier" ═════════════════════════════

/// <summary>
/// Door safety: the customer (food order) or sender (parcel) says the person at the door doesn't match the courier
/// in their app. Phloem staff are emailed at once; the customer is told not to open the door.
/// </summary>
/// <param name="Kind">Food order or parcel.</param>
/// <param name="Reference">The order or tracking number.</param>
/// <param name="Note">What doesn't match (optional).</param>
public sealed record RaiseCourierConcernCommand(CourierConcernKind Kind, string Reference, string? Note)
    : IRequest<Result<CourierConcernRaisedDto>>;

/// <summary>Handles <see cref="RaiseCourierConcernCommand"/>.</summary>
public sealed class RaiseCourierConcernCommandHandler(
    ICurrentUser currentUser,
    IOrderRepository orders,
    IShipmentRepository shipments,
    IUserProfileRepository profiles,
    IAccountService accounts,
    ICourierConcernRepository concerns,
    IEmailSender email,
    IUnitOfWork unitOfWork,
    TimeProvider time,
    ILogger<RaiseCourierConcernCommandHandler> logger)
    : IRequestHandler<RaiseCourierConcernCommand, Result<CourierConcernRaisedDto>>
{
    /// <summary>Only for the caller's own delivery while it's on its way. Saves the alert, then emails the team.</summary>
    /// <returns>What to do now; or <see cref="DeliveryErrors.ConcernNotPossible"/>.</returns>
    public async Task<Result<CourierConcernRaisedDto>> Handle(RaiseCourierConcernCommand command, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var reference = command.Reference.Trim();

        Guid? courierId; string? courierName; Country country; string address;
        if (command.Kind == CourierConcernKind.Order)
        {
            var order = await orders.GetByOrderNumberAsync(reference, ct);
            if (order is null || order.CustomerId != userId || order.Status != OrderStatus.OutForDelivery)
                return DeliveryErrors.ConcernNotPossible;
            (courierId, courierName, country, address) =
                (order.CourierId, order.CourierName, order.DeliveryCountry, order.DeliveryAddressLine);
        }
        else
        {
            var shipment = await shipments.GetByTrackingNumberAsync(reference, ct);
            if (shipment is null || shipment.SenderId != userId || shipment.Status != ShipmentStatus.OutForDelivery)
                return DeliveryErrors.ConcernNotPossible;
            (courierId, courierName, country, address) =
                (shipment.CourierId, shipment.CourierName, shipment.ToCountry,
                 $"{shipment.RecipientAddressLine}, {shipment.RecipientCity}");
        }

        var concern = CourierConcern.Raise(command.Kind, reference, userId, courierId, courierName, country,
                                           command.Note, time.GetUtcNow().UtcDateTime);
        concerns.Add(concern);
        await unitOfWork.SaveChangesAsync(ct);

        await AlertTeamAsync(concern, address, ct);

        var emergency = DoorSafety.EmergencyNumber(country);
        return new CourierConcernRaisedDto(
            "Please don't open the door. Phloem staff have been alerted and will contact you. " +
            $"If you feel in danger, call {emergency} now.",
            emergency);
    }

    private async Task AlertTeamAsync(CourierConcern c, string address, CancellationToken ct)
    {
        try
        {
            var names = await profiles.GetFullNamesAsync([c.RaisedBy], ct);
            var contact = await accounts.GetContactAsync(c.RaisedBy, ct);
            var phone = contact.IsSuccess ? contact.Value.PhoneNumber : null;
            string H(string? s) => WebUtility.HtmlEncode(s ?? "–");

            await email.SendToTeamAsync(
                $"URGENT: \"This isn't my courier\" on {c.Reference}",
                "<p><b>A customer says the person at their door is not the courier shown in their app.</b> Please " +
                "call them now.</p>" +
                $"<p>{(c.Kind == CourierConcernKind.Order ? "Order" : "Parcel")}: <b>{H(c.Reference)}</b> " +
                $"({H(c.Country.DisplayName())})<br>Customer: {H(names.GetValueOrDefault(c.RaisedBy))}, phone {H(phone)}" +
                $"<br>Address: {H(address)}<br>Courier in the app: {H(c.CourierName)}<br>What they said: {H(c.Note)}</p>" +
                "<p>Close it on Admin → Couriers → Alerts once dealt with.</p>",
                ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Couldn't email the team about courier alert {ConcernId} ({Reference}).", c.Id, c.Reference);
        }
    }
}

// ═════════════════════════════ Staff: Admin → Couriers → Alerts ═════════════════════════════

/// <summary>Alerts in the person's countries: open ones (oldest first) or closed ones.</summary>
public sealed record GetCourierConcernsQuery(bool Closed = false, int Page = 1, int PageSize = 20)
    : IRequest<Result<PagedResult<CourierConcernDto>>>;

/// <summary>Handles <see cref="GetCourierConcernsQuery"/>.</summary>
public sealed class GetCourierConcernsQueryHandler(ICurrentUser currentUser, ICourierConcernRepository concerns,
                                                   IUserProfileRepository profiles, IAccountService accounts)
    : IRequestHandler<GetCourierConcernsQuery, Result<PagedResult<CourierConcernDto>>>
{
    /// <summary>One page with names and the customer's phone (staff call them).</summary>
    public async Task<Result<PagedResult<CourierConcernDto>>> Handle(GetCourierConcernsQuery query, CancellationToken ct)
    {
        var page = new PageRequest { Page = query.Page, PageSize = query.PageSize };
        var paged = await concerns.GetForStaffAsync(!query.Closed, currentUser.CountryLimit(), page, ct);
        var ids = paged.Items.Select(c => c.RaisedBy)
                       .Concat(paged.Items.Where(c => c.ClosedBy is not null).Select(c => c.ClosedBy!.Value))
                       .Distinct().ToList();
        var names = await profiles.GetFullNamesAsync(ids, ct);

        var items = new List<CourierConcernDto>();
        foreach (var c in paged.Items)
        {
            var contact = await accounts.GetContactAsync(c.RaisedBy, ct);
            items.Add(new CourierConcernDto(
                c.Id, c.Kind, c.Reference, c.Country, names.GetValueOrDefault(c.RaisedBy, "Unknown user"),
                contact.IsSuccess ? contact.Value.PhoneNumber : null, c.CourierName, c.Note, c.RaisedAtUtc, c.IsClosed,
                c.ClosedBy is { } by ? names.GetValueOrDefault(by, "Unknown user") : null, c.ClosedAtUtc, c.StaffNote));
        }
        return new PagedResult<CourierConcernDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }
}

/// <summary>How many alerts are open in the person's countries.</summary>
public sealed record GetCourierConcernCountQuery : IRequest<Result<int>>;

/// <summary>Handles <see cref="GetCourierConcernCountQuery"/>.</summary>
public sealed class GetCourierConcernCountQueryHandler(ICurrentUser currentUser, ICourierConcernRepository concerns)
    : IRequestHandler<GetCourierConcernCountQuery, Result<int>>
{
    /// <summary>The number open.</summary>
    public async Task<Result<int>> Handle(GetCourierConcernCountQuery query, CancellationToken ct) =>
        await concerns.CountOpenAsync(currentUser.CountryLimit(), ct);
}

/// <summary>Staff dealt with an alert (what they found / did).</summary>
public sealed record CloseCourierConcernCommand(Guid Id, string? Note) : IRequest<Result>;

/// <summary>Handles <see cref="CloseCourierConcernCommand"/>.</summary>
public sealed class CloseCourierConcernCommandHandler(ICurrentUser currentUser, ICourierConcernRepository concerns,
                                                      IStaffAuditRepository audit, IUnitOfWork unitOfWork,
                                                      TimeProvider time)
    : IRequestHandler<CloseCourierConcernCommand, Result>
{
    /// <summary>Closes it and records it in the audit log.</summary>
    /// <returns>Success; or <see cref="DeliveryErrors.ConcernNotFound"/>, <see cref="DeliveryErrors.ConcernAlreadyClosed"/>.</returns>
    public async Task<Result> Handle(CloseCourierConcernCommand command, CancellationToken ct)
    {
        var staffId = currentUser.UserId ?? throw new InvalidOperationException("This action requires a signed-in user.");
        var concern = await concerns.GetByIdAsync(command.Id, ct);
        if (concern is null || !currentUser.CoversCountry(concern.Country)) return DeliveryErrors.ConcernNotFound;

        var closed = concern.Close(staffId, command.Note, time.GetUtcNow().UtcDateTime);
        if (closed.IsFailure) return closed;

        audit.Add(StaffAuditEntry.Create(staffId, StaffAction.CourierConcernClosed,
                                         $"Courier alert on {concern.Reference}", concern.Country, command.Note));
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}
