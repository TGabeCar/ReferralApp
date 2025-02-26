using System.Security.Cryptography;
using Microsoft.Maui.Platform;
using ReferralApp128.Login;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace ReferralApp128;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(RouteManager.Registration);
    }

    private async void OnForgotYourPass(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(RouteManager.ForgotPassword);
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text;
        string password = PasswordEntry.Text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Error", "Please enter valid credentials", "OK");
            return;
        }

        try
        {
            var firebaseHelper = new FirebaseHelper();
            bool isLoggedIn = await firebaseHelper.SignInWithEmailPassword(email, password);

            if (!isLoggedIn)
            {
                await DisplayAlert("Error", "Invalid credentials. Please try again.", "OK");
                return;
            }

            bool isVerified = await firebaseHelper.IsEmailVerified(email, password);

            if (isVerified)
            {
                Preferences.Set("IsLoggedIn", true);
                Preferences.Set("UserEmail", email);

                string userType = await SQLHelper.GetUserTypeByEmail(email);

                // Create a new instance of the appropriate shell
                Application.Current.MainPage = userType == "Referrant"
                    ? new AppShellBusiness()
                    : new AppShell();
            }
            else
            {
                await DisplayAlert("Error", "Please verify your email before logging in.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }

    private async void OnEntryFocused(object sender, FocusEventArgs e)
    {
        if (sender is Entry entry)
        {
            // Give the UI time to update and keyboard to appear
            await Task.Delay(300);

            // Get the parent StackLayout of the Entry
            var stackLayout = entry.Parent as StackLayout;
            if (stackLayout != null)
            {
                // Calculate the position to scroll to
                double y = stackLayout.Bounds.Y;

                // Get all parent elements' Y positions
                var parent = stackLayout.Parent;
                while (parent != null && parent is not ScrollView)
                {
                    if (parent is View view)
                    {
                        y += view.Bounds.Y;
                    }
                    parent = parent.Parent;
                }

                // Adjust the padding to scroll less
                y -= 30;

                // Scroll to the calculated position
                await MainScrollView.ScrollToAsync(0, Math.Max(0, y), true);
            }
        }
    }
}
