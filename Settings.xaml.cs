namespace ReferralApp106;

public partial class Settings : ContentPage
{
    public Settings()
    {
        InitializeComponent();
    }

    private void OnDefaultClicked(object sender, EventArgs e)
    {
        // Add your logic here
    }
    private void OnLogOutClicked(object sender, EventArgs e)
    {
        // Clear login state
        Preferences.Set("IsLoggedIn", false);

        // Redirect to login page
        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }

}
