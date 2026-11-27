using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Phloem.Application;
using Phloem.Infrastructure.Services.Accounts;
using Phloem.Infrastructure.Services.Approvals;
using Phloem.Infrastructure.Services.Chat;
using Phloem.Infrastructure.Services.Reviews;
using Phloem.Infrastructure.Settings.Ai;
using Phloem.Infrastructure.Settings.Moderation;
using Phloem.Infrastructure.Settings.Application;
using Phloem.Infrastructure.Settings.Approvals;
using Phloem.Infrastructure.Settings.Contact;
using Phloem.Infrastructure.Settings.Email;
using Phloem.Infrastructure.Settings.Identity;
using Phloem.Infrastructure.Settings.Images;
using Phloem.Infrastructure.Settings.Search;
using Phloem.Infrastructure.Settings.Storage;
using Phloem.Persistence;

namespace Phloem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddApplication();                   // MediatR pipeline, validators, caching, TimeProvider
            services.AddPersistence(configuration);      // SQL Server DbContext, unit of work, repositories

            services.AddApplicationSettings(configuration);
            services.AddEmail(configuration);
            services.AddContact(configuration);   // Contact us details (GET /api/contact)
            services.AddApprovals(configuration); // two-person approval: how long changes may wait
            services.AddAi(configuration);        // AI model, prompts, call log (off until there's a key)
            services.AddModeration(configuration); // AI checks of dishes, shop names, dish names, Contact messages
            services.AddStorage(configuration);
            services.AddImages(configuration);
            services.AddSearch();                 // cached dish-name index for "sounds-like" search                     
            services.AddPhloemIdentity(configuration);  

            // Background tasks
            services.AddHostedService<SuspensionExpiryService>();   // hourly: lift suspensions that have ended
            services.AddHostedService<ApprovalExpiryService>();     // every 15 min: expire changes nobody decided
            services.AddHostedService<ChatEmailService>();          // every minute: email about unseen chat messages
            services.AddHostedService<ReviewInvitationService>();   // every 30 minutes: "How did we do?" emails

            // Add infrastructure layer services here




            return services;
        }
    }
}
