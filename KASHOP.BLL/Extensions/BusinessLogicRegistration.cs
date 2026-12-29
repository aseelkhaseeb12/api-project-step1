using KASHOP.BLL.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace KASHOP.BLL.Extensions
{
    public static class BusinessLogicRegistration
    {
        public static IServiceCollection AddBusinessLogicLayer(this IServiceCollection service)
        {
            service.AddScoped<ICategoryService, CategoryService>();
            service.AddScoped<IFileService, FileService>();
            service.AddScoped<IProductService, ProductService>();
            service.AddScoped<ITokenService, TokenService>();
            service.AddScoped<IAuthService, AuthService>();
            service.AddTransient<IEmailService, EmailService>();
            service.AddTransient<IUserManagementService, UserManagementService>();
            service.AddTransient<ICartService, CartService>();

            MapsterConfig.RegisterMappings();

            return service;
        }
    }
}
