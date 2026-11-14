using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace Phloem.Presentation.Settings.RateLimiting;

/// <summary>
/// Request limits (ASP.NET Core's built-in rate limiter, no extra package), for endpoints anyone can call that
/// could be abused: sending a Contact us message, and asking which LGA a town is in (it can call the AI).
/// </summary>
/// <remarks>
/// Counted per connection address. A refused request gets 429 with a ProblemDetails message the website and app
/// show as it is.
/// </remarks>
public static class RateLimitingSetup
{
    /// <summary>Policy name for <c>POST /api/contact/messages</c>.</summary>
    public const string ContactPolicy = "contact";

    /// <summary>Messages allowed per window.</summary>
    public const int ContactPermitLimit = 5;

    /// <summary>The window.</summary>
    public static readonly TimeSpan ContactWindow = TimeSpan.FromMinutes(10);

    /// <summary>Policy name for <c>POST /api/locations/towns/suggest</c> (may call the AI).</summary>
    public const string TownSuggestionPolicy = "town-suggestion";

    /// <summary>Town suggestions allowed per window (a customer types one or two towns per parcel).</summary>
    public const int TownSuggestionPermitLimit = 20;

    /// <summary>The town suggestion window.</summary>
    public static readonly TimeSpan TownSuggestionWindow = TimeSpan.FromMinutes(10);

    /// <summary>Registers the policies.</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddPhloemRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(ContactPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = ContactPermitLimit,
                        Window = ContactWindow,
                        QueueLimit = 0
                    }));

            options.AddPolicy(TownSuggestionPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = TownSuggestionPermitLimit,
                        Window = TownSuggestionWindow,
                        QueueLimit = 0
                    }));

            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    type = "https://tools.ietf.org/html/rfc6585#section-4",
                    title = "Too many requests",
                    status = StatusCodes.Status429TooManyRequests,
                    code = "RateLimit.TooManyRequests",
                    detail = context.HttpContext.Request.Path.StartsWithSegments("/api/locations")
                        ? "You've looked up several towns in a short time. Please choose the LGA from the list, or try again in a few minutes."
                        : "You've sent several messages in a short time. Please wait a few minutes and try again."
                }, ct);
            };
        });

        return services;
    }
}
