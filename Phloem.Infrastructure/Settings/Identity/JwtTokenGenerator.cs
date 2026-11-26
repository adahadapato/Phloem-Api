using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Phloem.Domain.Enums;
using Phloem.Domain.Models;
using Phloem.Domain.Rules;
using Phloem.Persistence.Configurations.Identity;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Phloem.Infrastructure.Settings.Identity;

/// <summary>
/// Makes the two tokens of a signed-in session:
/// <list type="number">
///   <item><description><b>Access token:</b> a signed JWT (HS256) with the user's Id, email and roles, plus staff
///   permissions and countries for staff; short-lived
///   (<see cref="JwtSettings.ExpiryMinutes"/>).</description></item>
///   <item><description><b>Refresh token:</b> 64 random bytes, URL-safe; long-lived
///   (<see cref="JwtSettings.RefreshTokenDays"/>), but for sellers and staff never past their sign-in limit
///   (<see cref="SessionPolicy"/>). Only its hash is ever stored.</description></item>
/// </list>
/// </summary>
/// <remarks>Makes tokens only; storing, rotating and revoking refresh tokens is <c>AuthService</c>'s job.</remarks>
internal sealed class JwtTokenGenerator(IOptions<JwtSettings> options, TimeProvider clock)
{
    /// <summary>Refresh-token size: 64 bytes = 512 bits, far beyond guessing.</summary>
    private const int RefreshTokenBytes = 64;

    /// <summary>Thread-safe; one instance for the whole app.</summary>
    private static readonly JsonWebTokenHandler Handler = new();

    // ───────────────────────────── 1. Access token ─────────────────────────────

    /// <summary>Creates a signed access token for a user.</summary>
    /// <param name="user">The signed-in user.</param>
    /// <param name="roles">The user's roles (one claim each).</param>
    /// <param name="access">Staff permissions and countries (one claim each); <see cref="StaffAccess.None"/> for
    /// everyone who isn't staff.</param>
    /// <returns>The token and when it expires.</returns>
    public IssuedToken CreateAccessToken(ApplicationUser user, IEnumerable<string> roles, StaffAccess access)
    {
        var settings = options.Value;
        var now = clock.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(settings.ExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtClaimNames.UserId, user.Id.ToString()),
            new(JwtClaimNames.TokenId, Guid.NewGuid().ToString())
        };
        if (!string.IsNullOrWhiteSpace(user.Email))
            claims.Add(new Claim(JwtClaimNames.Email, user.Email));
        claims.AddRange(roles.Select(role => new Claim(JwtClaimNames.Role, role)));
        claims.AddRange(access.Permissions.Select(permission => new Claim(JwtClaimNames.Permission, permission)));
        claims.AddRange(access.Countries.Select(country => new Claim(JwtClaimNames.Country, country)));

        var token = Handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            Subject = new ClaimsIdentity(claims),
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(settings.CreateSigningKey(), SecurityAlgorithms.HmacSha256)
        });

        return new IssuedToken(token, now, expires);
    }

    // ───────────────────────────── 2. Refresh token ─────────────────────────────

    /// <summary>Creates a new random refresh token (not yet stored).</summary>
    /// <param name="kind">How strict the sign-in is (from the person's roles).</param>
    /// <param name="signedInAtUtc">When the person signed in; null = now (a new sign-in).</param>
    /// <returns>The raw token (give it to the app once; store only its hash) and its lifetime; null when the
    /// person's sign-in limit has already passed (they must sign in again).</returns>
    public IssuedToken? CreateRefreshToken(SessionKind kind, DateTime? signedInAtUtc = null)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var endsAt = SessionPolicy.RefreshTokenEndsAt(kind, signedInAtUtc ?? now, now, SessionLimits);
        if (endsAt <= now) return null;

        var value = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(RefreshTokenBytes));
        return new IssuedToken(value, now, endsAt);
    }

    /// <summary>The sign-in limits from settings.</summary>
    public SessionLimits SessionLimits => options.Value.ToSessionLimits();
}

/// <summary>A token as handed to the app, with its lifetime.</summary>
/// <param name="Value">The token itself.</param>
/// <param name="IssuedAtUtc">When it was made.</param>
/// <param name="ExpiresAtUtc">When it stops working.</param>
internal sealed record IssuedToken(string Value, DateTime IssuedAtUtc, DateTime ExpiresAtUtc);