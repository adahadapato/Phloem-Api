namespace Phloem.Domain.Models;

/// <summary>
/// The sign-in limits from settings (<c>Jwt</c> section), handed to <see cref="Rules.SessionPolicy"/>.
/// </summary>
/// <param name="RefreshTokenDays">How long a sign-in lasts without being used (everyone; buyers have only this).</param>
/// <param name="SellerSessionHours">Sellers and couriers must sign in again this long after signing in.</param>
/// <param name="StaffSessionHours">Admins and staff must sign in again this long after signing in.</param>
/// <param name="SellerIdleMinutes">Sellers and couriers: the app / website locks after this long out of use.</param>
/// <param name="StaffIdleMinutes">Admins and staff: the app / website locks after this long out of use.</param>
public sealed record SessionLimits(
    int RefreshTokenDays,
    int SellerSessionHours,
    int StaffSessionHours,
    int SellerIdleMinutes,
    int StaffIdleMinutes);
