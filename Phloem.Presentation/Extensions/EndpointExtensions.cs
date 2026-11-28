using Phloem.Presentation.Endpoints.Locations;
using Phloem.Presentation.Endpoints.Auth;
using Phloem.Presentation.Endpoints.Commissions;
using Phloem.Presentation.Endpoints.ContactUs;
using Phloem.Presentation.Endpoints.Legal;
using Phloem.Presentation.Endpoints.ParcelItemRules;
using Phloem.Presentation.Endpoints.Countries;
using Phloem.Presentation.Endpoints.Deliveries;
using Phloem.Presentation.Endpoints.DeliveryPricings;
using Phloem.Presentation.Endpoints.DishCatalogs;
using Phloem.Presentation.Endpoints.Dishes;
using Phloem.Presentation.Endpoints.Me;
using Phloem.Presentation.Endpoints.Orders;
using Phloem.Presentation.Endpoints.ShipmentRoutes;
using Phloem.Presentation.Endpoints.Shipments;
using Phloem.Presentation.Endpoints.Shops;
using Phloem.Presentation.Endpoints.Users;
using Phloem.Presentation.Endpoints.Staff;
using Phloem.Presentation.Endpoints.Ai;
using Phloem.Presentation.Endpoints.Approvals;
using Phloem.Presentation.Endpoints.Seo;
using Phloem.Presentation.Endpoints.Moderation;
using Phloem.Presentation.Endpoints.Chat;
using Phloem.Presentation.Endpoints.Reviews;
using Phloem.Presentation.Endpoints.Couriers;
using Phloem.Presentation.Settings.Realtime;

namespace Phloem.Presentation.Extensions;

/// <summary>
/// Maps every endpoint, so Program.cs has one line. Feature groups live under <c>/api</c> (each feature file holds its
/// user AND admin endpoints); <c>/health</c> and signed private-file links sit outside it.
/// </summary>
public static class EndpointExtensions
{
    /// <summary>Maps all endpoints.</summary>
    /// <param name="app">The web application.</param>
    /// <returns>The same application, for chaining.</returns>
    public static WebApplication MapPhloemEndpoints(this WebApplication app)
    {
        // 1. API groups
        var api = app.MapGroup("/api");
        api.MapCountryEndpoints();           // /api/countries
        api.MapAuthEndpoints();              // /api/auth
        api.MapMeEndpoints();                // /api/me
        api.MapShopEndpoints();              // /api/shops            + /api/admin/shops
        api.MapDishEndpoints();              // /api/shops/mine/dishes
        api.MapDishCatalogEndpoints();       // /api/dish-catalog     + /api/admin/dish-catalog
        api.MapCommissionEndpoints();        //                         /api/admin/commissions
        api.MapDeliveryPricingEndpoints();   // /api/delivery-windows + /api/admin/delivery-pricing
        api.MapShipmentRouteEndpoints();     //                         /api/admin/shipment-routes
        api.MapOrderEndpoints();             // /api/orders           + /api/shops/mine/orders
        api.MapAdminOrderEndpoints();        //                         /api/admin/orders (read-only)
        api.MapShipmentEndpoints();          // /api/shipments + /api/track + /api/staff/shipments
        api.MapLocationEndpoints();          // /api/locations        + /api/admin/locations (zones, towns)
        api.MapUserEndpoints();              //                         /api/admin/users (suspend / reinstate)
        api.MapStaffEndpoints();             //                         /api/admin/staff + /api/admin/audit
        api.MapApprovalEndpoints();          //                         /api/admin/approvals (two-person rule)
        api.MapAiEndpoints();                //                         /api/admin/ai (prompts, spend, call log)
        api.MapSeoEndpoints();               // /api/seo              + /api/admin/seo
        api.MapModerationEndpoints();        //                         /api/admin/moderation
        api.MapChatEndpoints();              // /api/orders/{n}/chat + /api/me/chats + /api/admin/chats
        api.MapReviewEndpoints();            // /api/orders/{n}/review + /api/shipments/{t}/review + /api/reviews + /api/admin/reviews
        api.MapLegalEndpoints();             // /api/legal            + /api/admin/legal
        api.MapParcelItemRuleEndpoints();    // /api/parcel-rules     + /api/admin/parcel-rules
        api.MapContactEndpoints();           // /api/contact          + /api/admin/contact-messages
        api.MapDeliveryEndpoints();          // /api/deliveries       + /api/staff/couriers
        api.MapCourierEndpoints();           // /api/couriers/me      + /api/admin/couriers (registration: vehicle)

        // 1b. Live updates: /hubs/chat (not in Swagger)
        app.MapPhloemHubs();

        // 2. Search engines and chat apps: /sitemap.xml, /share/shops/{id} (not in Swagger)
        app.MapSitemapAndShareLinks();

        // 3. Private documents through signed links, e.g. /private-files/…?expires=…&sig=… (not in Swagger)
        app.MapPrivateFiles();

        // 4. Health (not in Swagger)
        app.MapGet("/health",
                () => Results.Ok(
                    new
                    {
                        status = "healthy",
                        timestamp = DateTime.UtcNow
                    }))
            .ExcludeFromDescription();

        return app;
    }
}
