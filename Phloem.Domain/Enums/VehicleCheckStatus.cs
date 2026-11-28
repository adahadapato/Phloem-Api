namespace Phloem.Domain.Enums;

/// <summary>Where a courier's vehicle details are. A person always makes the final decision (the AI never rejects).</summary>
public enum VehicleCheckStatus
{
    /// <summary>Sent; waiting for staff on Admin → Couriers (with the AI's finding attached).</summary>
    WaitingForStaff = 1,

    /// <summary>Staff approved it.</summary>
    Approved = 2,

    /// <summary>Staff rejected it, with a reason the courier sees (they can send new details).</summary>
    Rejected = 3,

    /// <summary>The courier sent newer details; kept for the record.</summary>
    Replaced = 4
}
