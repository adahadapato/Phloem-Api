namespace Phloem.Domain.Enums;

/// <summary>
/// How strict a person's sign-in is, from their roles (<see cref="Rules.SessionPolicy.KindFor"/>). The strictest role
/// wins: an admin who also has a shop is <see cref="Staff"/>.
/// </summary>
public enum SessionKind
{
    /// <summary>Buyers only: "Remember me" works, the sign-in lasts until it's unused for
    /// <c>Jwt:RefreshTokenDays</c>, no lock in the background.</summary>
    Buyer,

    /// <summary>Sellers and couriers: sign in again <c>Jwt:SellerSessionHours</c> after signing in (7 days), and
    /// after <c>Jwt:SellerIdleMinutes</c> in the background (60). Not kept on the device when the app closes, unless
    /// fingerprint / Face ID sign-in is on.</summary>
    Seller,

    /// <summary>Admin and every staff job role: sign in again <c>Jwt:StaffSessionHours</c> after signing in (12),
    /// and after <c>Jwt:StaffIdleMinutes</c> in the background (15). Not kept on the device when the app closes,
    /// unless fingerprint / Face ID sign-in is on.</summary>
    Staff
}
