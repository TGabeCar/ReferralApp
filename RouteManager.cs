using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferralApp128
{
    public static class RouteManager
    {
        // Constants for route names
        public const string Home = "HomeTab";
        public const string BusinessHome = "BusinessHomeTab";
        public const string Explore = "ExploreTab";
        public const string Referrals = "ReferralsTab";
        public const string RegularPayments = "PaymentsTab";
        public const string BusinessPayments = "BusinessPaymentsTab";
        public const string RegularSettings = "SettingsTab";
        public const string BusinessSettings = "BusinessSettingsTab";
        public const string CompanyDetails = "CompanyDetailsPage";
        public const string ReferralCode = "ReferralCode";
        public const string Registration = "Registration";
        public const string ForgotPassword = "ForgotPassword";
        public const string Login = "LoginPage";
        public const string RedeemCode = "RedeemCode";
        public const string MyDeals = "MyDealsScreen";
        public const string AmbassadorLevels = "AmbassadorLevelsPage";
        public const string UserStats = "UserStats";

        public static void RegisterRoutes()
        {
            // Register common routes
            Routing.RegisterRoute(Explore, typeof(CompanyBrowser));
            Routing.RegisterRoute(CompanyDetails, typeof(CompanyDetails));

            // Register user authentication routes
            Routing.RegisterRoute(Registration, typeof(Registration));
            Routing.RegisterRoute(ForgotPassword, typeof(ForgotPassword));
            Routing.RegisterRoute(Login, typeof(LoginPage));

            // Register regular user routes
            Routing.RegisterRoute(Home, typeof(MainPage));
            Routing.RegisterRoute(RegularPayments, typeof(Payment));
            Routing.RegisterRoute(RegularSettings, typeof(Settings));
            Routing.RegisterRoute(RedeemCode, typeof(RedeemCode));
            Routing.RegisterRoute(ReferralCode, typeof(ReferralCode));
            Routing.RegisterRoute(Referrals, typeof(ReferencesPage));
            Routing.RegisterRoute(AmbassadorLevels, typeof(AmbassadorLevelsPage));

            // Register business user routes
            Routing.RegisterRoute(BusinessHome, typeof(MainPageBusiness));
            Routing.RegisterRoute(BusinessPayments, typeof(BusinessPayment));
            Routing.RegisterRoute(BusinessSettings, typeof(BusinessSettings));
            Routing.RegisterRoute(MyDeals, typeof(MyDealsScreen));
            Routing.RegisterRoute(UserStats, typeof(UserStats));
        }
    }

}
