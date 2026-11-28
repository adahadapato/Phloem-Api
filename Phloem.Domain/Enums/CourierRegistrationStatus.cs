namespace Phloem.Domain.Enums;

/// <summary>Where someone's courier registration is.</summary>
public enum CourierRegistrationStatus
{
    /// <summary>Started: adding vehicle and documents, not sent yet.</summary>
    Draft = 1,

    /// <summary>Sent; waiting for staff (Admin, or the country's Country Manager).</summary>
    WaitingForStaff = 2,

    /// <summary>Approved: has the Courier role and can be given deliveries (and deliver their own shop's orders).</summary>
    Approved = 3,

    /// <summary>Not approved, with a reason; the person fixes what's marked and sends again.</summary>
    Rejected = 4
}
