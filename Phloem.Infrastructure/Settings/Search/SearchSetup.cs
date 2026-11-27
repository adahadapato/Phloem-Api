using Microsoft.Extensions.DependencyInjection;
using Phloem.Domain.Interfaces;

namespace Phloem.Infrastructure.Settings.Search;

/// <summary>Registers what search needs beyond the database.</summary>
public static class SearchSetup
{
    /// <summary>The cached dish-name index for "sounds-like" search (scoped: it reads the dish-name list).</summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same collection.</returns>
    public static IServiceCollection AddSearch(this IServiceCollection services)
    {
        services.AddScoped<IDishNameIndex, DishNameIndex>();
        return services;
    }
}
