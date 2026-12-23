using KASHOP.PL.Utils;

namespace KASHOP.PL.Extensions
{
    public static class SeedingRegistration
    {
        public static IServiceCollection AddSeeders(this IServiceCollection service)
        {
            service.AddScoped<ISeedData, RoleSeedData>();
            service.AddScoped<ISeedData, UserSeedData>();
            return service;
        }
    }
}
