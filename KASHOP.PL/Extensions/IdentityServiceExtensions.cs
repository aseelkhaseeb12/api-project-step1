using KASHOP.BLL;
using KASHOP.DAL.Data;
using KASHOP.DAL.Models;
using KASHOP.PL.Utils;
using Microsoft.AspNetCore.Identity;

namespace KASHOP.PL.Extensions
{
    public static class IdentityServiceExtensions
    {
        public static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {
            services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

            services.AddScoped<ISeedData, RoleSeedData>();
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}