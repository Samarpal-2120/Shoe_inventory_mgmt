using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SIM.Application.Interface;
using SIM.Models;

namespace SIM.Application.Configuration
{
    public static class ConfigurationService
    {
        public static void AddBusinessServices(this IServiceCollection services)
        {
            services.AddScoped<IShoesService, ShoesService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IPasswordHasher<Users>, PasswordHasher<Users>>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IVariantService, VariantService>();

        }
    }
}
