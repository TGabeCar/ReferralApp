using Microsoft.Maui.Controls;

namespace ReferralApp111
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Set a temporary MainPage with a loading indicator
            MainPage = new ContentPage
            {
                Content = new Grid
                {
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalOptions = LayoutOptions.Center,
                    Children =
                        {
                            new ActivityIndicator
                            {
                                IsRunning = true,
                                VerticalOptions = LayoutOptions.Center,
                                HorizontalOptions = LayoutOptions.Center,
                                Color = Color.FromArgb("#522cd4"), // Set color to make it more visible
                                WidthRequest = 50, // Set width to make it more visible
                                HeightRequest = 50 // Set height to make it more visible
                            }
                        }
                },
                BackgroundColor = Colors.White // Set background color to make the indicator more visible
            };

            CheckLogIn();

            UserAppTheme = AppTheme.Light;
        }

        private async void CheckLogIn()
        {
            // Check if the user is logged in
            if (Preferences.ContainsKey("IsLoggedIn") && Preferences.Get("IsLoggedIn", false))
            {
                // User is already logged in
                string email = Preferences.Get("UserEmail", string.Empty);
                string userType = await SQLHelper.GetUserTypeByEmail(email);
                if (userType == "Referrant")
                {
                    MainPage = new AppShellBusiness();
                }
                else
                {
                    MainPage = new AppShell();
                }
            }
            else
            {
                // User is not logged in
                MainPage = new NavigationPage(new LoginPage());
            }
        }
    }
}
