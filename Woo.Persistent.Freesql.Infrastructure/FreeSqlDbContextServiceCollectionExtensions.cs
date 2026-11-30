using Microsoft.Extensions.DependencyInjection;
using Woo.Persistent.Freesql.Domain;

namespace Woo.Persistent.Freesql.Infrastructure
{
    /// <summary>
    /// FreeSql 上下文的 IOC 注册扩展。
    /// </summary>
    public static class FreeSqlDbContextServiceCollectionExtensions
    {
        public static IServiceCollection AddFreeSqlDbContext(
            this IServiceCollection services,
            FreeSqlOptions options)
        {
            ArgumentNullException.ThrowIfNull(services);
            ArgumentNullException.ThrowIfNull(options);

            services.AddSingleton<IFreeSqlDbContext>(_ => new FreeSqlDbContext(options));
            return services;
        }
    }
}
