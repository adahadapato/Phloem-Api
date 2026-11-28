using System.Net;
using Microsoft.Extensions.Logging;
using Phloem.Domain.Enums;
using Phloem.Domain.Interfaces;

namespace Phloem.Application.Features.Couriers.Common;

/// <summary>Courier registration emails: to the team when one is sent, and to the person when it's decided.
/// Sending problems are only logged (they never undo the action).</summary>
public sealed class CourierEmails(IEmailSender email, IAccountService accounts, ILogger<CourierEmails> logger)
{
    /// <summary>"Courier to check" to the team inbox.</summary>
    public async Task SubmittedAsync(string name, Country country, CancellationToken ct)
    {
        try
        {
            await email.SendToTeamAsync(
                $"Courier to check: {name}",
                $"<p><b>{WebUtility.HtmlEncode(name)}</b> ({WebUtility.HtmlEncode(country.DisplayName())}) sent a " +
                "courier registration.</p><p>Please check it on Admin → Couriers.</p>",
                ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Couldn't email the team about {Name}'s courier registration.", name);
        }
    }

    /// <summary>Tells the person they're approved, or what to fix.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="approved">The decision.</param>
    /// <param name="reason">Why not (when rejected).</param>
    /// <param name="ct">Cancels sending.</param>
    public async Task DecidedAsync(Guid userId, bool approved, string? reason, CancellationToken ct)
    {
        try
        {
            var contact = await accounts.GetContactAsync(userId, ct);
            if (contact.IsFailure) return;

            var (subject, body) = approved
                ? ("You're a Phloem courier",
                   "<p>Good news: your courier registration has been approved.</p>" +
                   "<p>Shops and Phloem staff can now give you deliveries. You'll find them under <b>My deliveries</b> " +
                   "in the Phloem app.</p>")
                : ("Your courier registration",
                   "<p>Phloem couldn't approve your courier registration yet:</p>" +
                   $"<blockquote>{WebUtility.HtmlEncode(reason ?? "")}</blockquote>" +
                   "<p>Open <b>Become a courier</b> in the Phloem app, fix what's marked and send it again.</p>");
            await email.SendAsync(contact.Value.Email, subject, body, EmailReplyTo.Support, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Couldn't email {UserId} about their courier registration.", userId);
        }
    }
}
