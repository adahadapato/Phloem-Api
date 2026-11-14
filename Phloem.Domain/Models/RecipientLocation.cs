namespace Phloem.Domain.Models;

/// <summary>
/// The recipient's place picked from Phloem's location lists (e.g. Lagos State → Eti-Osa LGA → Lekki).
/// Names are snapshots, so the shipment still reads correctly if a list changes later.
/// </summary>
/// <param name="RegionId">The state / region.</param>
/// <param name="RegionName">Its name, e.g. "Lagos".</param>
/// <param name="DistrictId">The LGA / district.</param>
/// <param name="DistrictName">Its name, e.g. "Eti-Osa".</param>
/// <param name="TownId">The known town or area, or null if the customer typed a new one.</param>
/// <param name="DeliveryZoneId">The region's delivery zone (for the door delivery charge), or null.</param>
public sealed record RecipientLocation(
    Guid RegionId,
    string RegionName,
    Guid DistrictId,
    string DistrictName,
    Guid? TownId,
    Guid? DeliveryZoneId);
