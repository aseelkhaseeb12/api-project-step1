using KASHOP.DAL.Data;
using KASHOP.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KASHOP.DAL.Extensions
{
    public static class DataAccessRegistration
    {
        public static IServiceCollection AddDataAccessLayer(this IServiceCollection service, IConfiguration configuration)
        {
            service.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            service.AddHttpContextAccessor();
            service.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            service.AddScoped<IUnitofWork, UnitOfWork>();

            return service;
        }
    }
}
