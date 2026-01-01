using Microsoft.Extensions.DependencyInjection;

namespace SIM.Infrastructure.Configuration
{
    public static class ConfigurationService
    {
        public static void AddRepositoryServices(this IServiceCollection services)
        {
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IReadOnlyRepository<>), typeof(ReadOnlyRepository<>));
        }
    }
}
