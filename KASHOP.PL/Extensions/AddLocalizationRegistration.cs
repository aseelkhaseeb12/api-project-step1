using KASHOP.BLL.Settings;
using Microsoft.AspNetCore.Localization;

namespace KASHOP.PL.Extensions
{
    public static class AddLocalizationRegistration
    {
        public static IServiceCollection AddLocalizationConfiguration(this IServiceCollection service)
        {
            service.Configure<RequestLocalizationOptions>(options => {
                options.SetDefaultCulture(SupportedLanguages.Default);
                options.AddSupportedCultures(SupportedLanguages.Languages);
                options.AddSupportedUICultures(SupportedLanguages.Languages);
                options.RequestCultureProviders = new List<IRequestCultureProvider>
                {
                    new AcceptLanguageHeaderRequestCultureProvider(),
                };
            });

            return service;
        }
    }
}
