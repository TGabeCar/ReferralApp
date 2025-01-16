namespace ReferralApp110;

public partial class Settings : ContentPage
{
    public Settings()
    {
        InitializeComponent();

        Populate();
    }

    private void Populate()
    {
        lblName.Text = UserSession.Instance.FullName;
        lblEmail.Text = UserSession.Instance.Email;
    }

    private void OnDefaultClicked(object sender, EventArgs e)
    {
        // Add your logic here
    }
    private void OnEditProfileClicked(object sender, EventArgs e)
    {
        // Add your logic here
    }
    private void OnLogOutClicked(object sender, EventArgs e)
    {
        // Clear login state
        Preferences.Set("IsLoggedIn", false);
        Preferences.Clear("UserEmail");

        // Redirect to login page
        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }

}
