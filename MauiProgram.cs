using Microsoft.Extensions.Logging;
using Microsoft.Maui.Devices.Sensors;

namespace ReferralApp129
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
            RegisterServices(builder.Services);

            // Register pages
            RegisterPages(builder.Services);

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }

        private static void RegisterServices(IServiceCollection services)
        {
            // Location services
            services.AddSingleton<IGeolocation>(Geolocation.Default);
            services.AddSingleton<IGeocoding>(Geocoding.Default);
            services.AddSingleton<LocationService>();

            // Business services
            services.AddSingleton<CompanyService>();
        }

        private static void RegisterPages(IServiceCollection services)
        {
            // Register shells
            services.AddTransient<AppShell>();
            services.AddTransient<AppShellBusiness>();

            // Common pages
            services.AddTransient<LoginPage>();
            services.AddTransient<Registration>();
            services.AddTransient<ForgotPassword>();
            services.AddTransient<CompanyBrowser>();
            services.AddTransient<CompanyDetails>();
            services.AddTransient<ReferencesPage>();
            services.AddTransient<ReferralCode>();
            services.AddTransient<RedeemCode>();

            // Regular user pages
            services.AddTransient<MainPage>();
            services.AddTransient<Payment>();
            services.AddTransient<Settings>();
            services.AddTransient<AmbassadorLevelsPage>(); 

            // Business user pages
            services.AddTransient<MainPageBusiness>();
            services.AddTransient<BusinessPayment>();
            services.AddTransient<BusinessSettings>();
            services.AddTransient<MyDealsScreen>();
            services.AddTransient<UserStats>(); 
        }
    }
}