using Microsoft.Extensions.DependencyInjection;

namespace Kentico.Xperience.Labs.ContentItemVersionCompare;

public static class ContentItemVersionCompareServiceCollectionExtensions
{
    /// <summary>
    /// Registers the Content Item Version Compare services.
    /// </summary>
    /// <remarks>
    /// The comparison itself is admin UI, which Xperience discovers through assembly attributes,
    /// so an application only needs this call to change a default.
    /// </remarks>
    /// <param name="services">Service collection to add to.</param>
    /// <param name="configure">Overrides the defaults in <see cref="VersionComparisonOptions"/>.</param>
    public static IServiceCollection AddContentItemVersionCompare(
        this IServiceCollection services,
        Action<VersionComparisonOptions>? configure = null)
    {
        if (configure is not null)
        {
            services.Configure(configure);
        }

        return services;
    }
}
