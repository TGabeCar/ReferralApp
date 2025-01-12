using Microsoft.Maui.Controls;

namespace ReferralApp106
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            UserAppTheme = AppTheme.Light;

            // Check if the user is logged in
            if (Preferences.ContainsKey("IsLoggedIn") && Preferences.Get("IsLoggedIn", false))
            {
                // User is already logged in
                MainPage = new AppShell();
            }
            else
            {
                // User is not logged in
                MainPage = new NavigationPage(new LoginPage());
            }
        }
    }
}
