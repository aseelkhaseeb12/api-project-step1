using KASHOP.BLL;
using KASHOP.BLL.Extensions;
using KASHOP.BLL.Settings;
using KASHOP.DAL.Data;
using KASHOP.DAL.Extensions;
using KASHOP.PL.Extensions;
using KASHOP.PL.Handlers;
using KASHOP.PL.Utils;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;

namespace KASHOP.PL
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Modular Service Extensions
            builder.Services.AddDataAccessLayer(builder.Configuration);
            builder.Services.AddBusinessLogicLayer();
            builder.Services.AddAuthenticationConfig(builder.Configuration);
            builder.Services.AddLocalizationConfiguration();
            builder.Services.AddSeeders();

            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            });

            var app = builder.Build();

            app.UseSerilogRequestLogging();
            app.UseExceptionHandler();

            // Configure the HTTP request pipeline.
            app.UseRequestLocalization(app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>().Value);

            MapsterConfig.RegisterMappings();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseStaticFiles();

            app.MapControllers();

            using (var scope = app.Services.CreateScope())
            {
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
                try
                {
                    var seeders = scope.ServiceProvider.GetServices<ISeedData>();
                    foreach (var seeder in seeders)
                    {
                        await seeder.DataSeed();
                    }
                }
                catch (Exception ex)
                {
                    logger.LogCritical(ex, "Database seeding failed , application will stop");
                    throw;
                }
            }

            app.Run();
        }
    }
}
