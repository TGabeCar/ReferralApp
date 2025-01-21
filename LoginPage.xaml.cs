using System.Security.Cryptography;
using Microsoft.Maui.Platform;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace ReferralApp117;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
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

            // First check if login is successful
            bool isLoggedIn = await firebaseHelper.SignInWithEmailPassword(email, password);

            if (!isLoggedIn)
            {
                await DisplayAlert("Error", "Invalid credentials. Please try again.", "OK");
                return;
            }

            // If login successful, check email verification
            bool isVerified = await firebaseHelper.IsEmailVerified(email, password);

            if (isVerified)
            {
                // Store login state and email
                Preferences.Set("IsLoggedIn", true);
                Preferences.Set("UserEmail", email);

                string userType = await SQLHelper.GetUserTypeByEmail(email);
                if (userType == "Referrant")
                {
                    Application.Current.MainPage = new AppShellBusiness();
                }
                else
                {
                    Application.Current.MainPage = new AppShell();
                }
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

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        // Navigate to the Registration page
        await Navigation.PushAsync(new Registration());
    }

    private async void OnForgotYourPass(object sender, EventArgs e)
    {
        // Navigate to the ForgotPassword page
        await Navigation.PushAsync(new ForgotPassword());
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
