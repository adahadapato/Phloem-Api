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

    /// <summary>Policy name for <c>POST /api/couriers/me/vehicle</c> (calls the AI with two photos).</summary>
    public const string CourierVehiclePolicy = "courier-vehicle";

    /// <summary>Vehicle details a person may send per window (a few retakes are normal).</summary>
    public const int CourierVehiclePermitLimit = 6;

    /// <summary>The vehicle details window.</summary>
    public static readonly TimeSpan CourierVehicleWindow = TimeSpan.FromHours(1);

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

            // Per signed-in person (the endpoint requires sign-in), so couriers sharing a network aren't blocked together
            options.AddPolicy(CourierVehiclePolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter(
                    context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                        ?? context.User.FindFirst("sub")?.Value
                        ?? context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = CourierVehiclePermitLimit,
                        Window = CourierVehicleWindow,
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
                        : context.HttpContext.Request.Path.StartsWithSegments("/api/couriers")
                            ? "You've sent your vehicle details several times in the last hour. Please wait a while and try again."
                            : "You've sent several messages in a short time. Please wait a few minutes and try again."
                }, ct);
            };
        });

        return services;
    }
}
