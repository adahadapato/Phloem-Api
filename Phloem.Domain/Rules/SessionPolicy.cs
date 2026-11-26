using Phloem.Domain.Constants;
using Phloem.Domain.Enums;
using Phloem.Domain.Models;

namespace Phloem.Domain.Rules;

/// <summary>
/// How long a sign-in lasts, by role (agreed 24 Nov 2026). Admins, staff and sellers can do more damage on a lost or
/// shared phone than buyers, so their sign-in is stricter.
/// </summary>
/// <remarks>
/// <list type="table">
///   <listheader><term>Kind</term><description>Rules</description></listheader>
///   <item><term><see cref="SessionKind.Staff"/> (Admin + job roles)</term>
///   <description>Sign in again 12 h after signing in; app / website locks after 15 min out of use.</description></item>
///   <item><term><see cref="SessionKind.Seller"/> (Seller, Courier)</term>
///   <description>Sign in again 7 days after signing in; locks after 60 min out of use.</description></item>
///   <item><term><see cref="SessionKind.Buyer"/></term>
///   <description>As before: the sign-in lasts until it's unused for 30 days; no lock.</description></item>
/// </list>
/// <para><b>"After signing in"</b> means after the password / two-step / Google sign-in, NOT after the last renewal:
/// every renewal carries the original time (<see cref="Entities.RefreshToken.SignedInAtUtc"/>), so using the app
/// non-stop doesn't extend it. A fingerprint / Face ID scan unlocks the app but doesn't restart this clock.</para>
/// <para>The numbers come from settings (<see cref="SessionLimits"/>), so the owners can change them without code.
/// The app and website get the lock minutes with every sign-in and renewal.</para>
/// </remarks>
public static class SessionPolicy
{
    /// <summary>The strictest kind among the person's roles.</summary>
    /// <param name="roles">The person's roles.</param>
    public static SessionKind KindFor(IEnumerable<string> roles)
    {
        var list = roles as IReadOnlyCollection<string> ?? roles.ToList();
        if (list.Any(r => Roles.Staff.Contains(r, StringComparer.OrdinalIgnoreCase))) return SessionKind.Staff;
        if (list.Any(r => string.Equals(r, Roles.Seller, StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(r, Roles.Courier, StringComparison.OrdinalIgnoreCase)))
            return SessionKind.Seller;
        return SessionKind.Buyer;
    }

    /// <summary>
    /// When a refresh token issued now must stop working: <paramref name="nowUtc"/> + RefreshTokenDays, but for
    /// sellers and staff never later than <paramref name="signedInAtUtc"/> + their session hours.
    /// </summary>
    /// <param name="kind">From <see cref="KindFor"/>.</param>
    /// <param name="signedInAtUtc">When the person signed in with their password / two-step / Google.</param>
    /// <param name="nowUtc">When the token is issued.</param>
    /// <param name="limits">From settings.</param>
    /// <returns>The end time. When it isn't after <paramref name="nowUtc"/>, the sign-in is over: sign in again.</returns>
    public static DateTime RefreshTokenEndsAt(SessionKind kind, DateTime signedInAtUtc, DateTime nowUtc,
                                              SessionLimits limits)
    {
        var unused = nowUtc.AddDays(limits.RefreshTokenDays);
        return kind switch
        {
            SessionKind.Staff => Earlier(unused, signedInAtUtc.AddHours(limits.StaffSessionHours)),
            SessionKind.Seller => Earlier(unused, signedInAtUtc.AddHours(limits.SellerSessionHours)),
            _ => unused
        };
    }

    /// <summary>Minutes out of use before the app / website locks; null for buyers (no lock).</summary>
    /// <param name="kind">From <see cref="KindFor"/>.</param>
    /// <param name="limits">From settings.</param>
    public static int? LockAfterMinutes(SessionKind kind, SessionLimits limits) => kind switch
    {
        SessionKind.Staff => limits.StaffIdleMinutes,
        SessionKind.Seller => limits.SellerIdleMinutes,
        _ => null
    };

    private static DateTime Earlier(DateTime a, DateTime b) => a <= b ? a : b;
}
