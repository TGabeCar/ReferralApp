using Microsoft.Extensions.Logging;
using Microsoft.Maui.Devices.Sensors;

namespace ReferralApp123
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register services
            builder.Services.AddSingleton<IGeolocation>(Geolocation.Default);
            builder.Services.AddSingleton<IGeocoding>(Geocoding.Default);
            builder.Services.AddSingleton<LocationService>();
            //builder.Services.AddSingleton<ICompanyService, CompanyService>();
            builder.Services.AddSingleton<CompanyService>();


            // Register pages
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<CompanyBrowser>();
            builder.Services.AddTransient<CompanyDetails>();
            builder.Services.AddTransient<ReferencesPage>();
            builder.Services.AddTransient<Payment>();
            builder.Services.AddTransient<Settings>();
            builder.Services.AddTransient<ReferralCode>();
            builder.Services.AddTransient<Registration>();
            builder.Services.AddTransient<ForgotPassword>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RedeemCode>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}