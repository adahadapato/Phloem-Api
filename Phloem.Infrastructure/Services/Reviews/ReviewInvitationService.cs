using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Phloem.Application.Features.Reviews.Commands;

namespace Phloem.Infrastructure.Services.Reviews;

/// <summary>
/// Every 30 minutes, emails "How did we do?" for orders and parcels delivered 3 hours to 14 days ago
/// (<see cref="SendReviewInvitationsCommand"/>), respecting "Order updates".
/// </summary>
/// <remarks>Same pattern as the other background tasks: a failed run is logged and tried again next time.</remarks>
internal sealed class ReviewInvitationService(IServiceScopeFactory scopes, ILogger<ReviewInvitationService> logger)
    : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan FirstRunDelay = TimeSpan.FromMinutes(3);

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await Task.Delay(FirstRunDelay, stoppingToken);

            using var timer = new PeriodicTimer(Interval);
            do
            {
                await RunOnceAsync(stoppingToken);
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // The API is stopping
        }
    }

    private async Task RunOnceAsync(CancellationToken ct)
    {
        try
        {
            await using var scope = scopes.CreateAsyncScope();
            var sent = await scope.ServiceProvider.GetRequiredService<ISender>().Send(new SendReviewInvitationsCommand(), ct);
            if (sent.IsSuccess && sent.Value > 0) logger.LogInformation("Sent {Count} review invitations.", sent.Value);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Review invitations failed; trying again in {Interval}.", Interval);
        }
    }
}
