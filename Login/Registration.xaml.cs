using System.Text.RegularExpressions;
using System.Security.Cryptography;
using Microsoft.Maui.Platform;
using ReferralApp128.Login;

namespace ReferralApp128;

public partial class Registration : ContentPage
{
    public Registration()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Navigate back to the Login page
        await Navigation.PopAsync();
    }
    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string phone = PhoneEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text?.Trim() ?? string.Empty;
        string confirmPassword = PasswordEntryConfirmation.Text?.Trim() ?? string.Empty;
        string fullName = FullNameEntry.Text?.Trim() ?? string.Empty; // Add FullNameEntry to your Registration.xaml page

        // Validate Full Name
        if (string.IsNullOrEmpty(fullName))
        {
            await DisplayAlert("Error", "Please enter a valid full name.", "OK");
            return;
        }

        // Validate email
        if (string.IsNullOrEmpty(email))
        {
            await DisplayAlert("Error", "Please enter your email.", "OK");
            return;
        }

        if (!IsValidEmailOrPhone(email))
        {
            await DisplayAlert("Error", "Please enter a valid email.", "OK");
            return;
        }

        // Validate email
        if (!string.IsNullOrEmpty(phone))
        {
            if (!IsValidEmailOrPhone(phone))
            {
                await DisplayAlert("Error", "Please enter a valid phone number.", "OK");
                return;
            }
        }

        // Validate password
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirmPassword))
        {
            await DisplayAlert("Error", "Please enter a password and confirm it.", "OK");
            return;
        }

        if (password != confirmPassword)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        if (password.Length < 6)
        {
            await DisplayAlert("Error", "Password must be at least 6 characters long.", "OK");
            return;
        }

        try
        {
            // Call backend method to create the user account
            bool userCreated = await CreateUserAccount(email, phone, password, fullName);

            if (userCreated)
            {
                var firebaseHelper = new FirebaseHelper();
                var idToken = await firebaseHelper.CreateUserAsync(email, password);
                await firebaseHelper.SendVerificationEmail(idToken);
                // Redirect user to the login page or show success message
                await DisplayAlert("Success", "Account created successfully! Please check your email to verifiy your account before logging in.", "OK");
                await Navigation.PushAsync(new LoginPage());  // Navigate to LoginPage (ensure this page exists)
            }
            else
            {
                await DisplayAlert("Error", "Account creation failed. Please try again later.", "OK");
            }
        }
        catch (Exception ex)
        {
            // Handle errors
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }
    // Validate if the input is a valid email or phone number
    private bool IsValidEmailOrPhone(string input)
    {
        return IsValidEmail(input) || IsValidPhoneNumber(input);
    }

    private bool IsValidEmail(string email)
    {
        var emailRegex = new Regex(@"^[\w-]+(\.[\w-]+)*@([\w-]+\.)+[a-zA-Z]{2,7}$");
        return emailRegex.IsMatch(email);
    }

    private bool IsValidPhoneNumber(string phone)
    {
        var phoneRegex = new Regex(@"^\+?\d{10,15}$");  // Simple phone number validation (adjust as necessary)
        return phoneRegex.IsMatch(phone);
    }

    // Mock method to create user account (replace with actual logic to create user in DB)
    private async Task<bool> CreateUserAccount(string email, string phone, string password, string fullName)
    {
        try
        {

            // Check if the user already exists in the database
            string checkQuery = "SELECT COUNT(*) AS UserCount FROM Users WHERE Email = @Email";
            var checkParameters = new Dictionary<string, object>
            {
                { "@Email", email }
            };

            if (!string.IsNullOrWhiteSpace(phone))
            {
                checkQuery += " OR PhoneNumber = @PhoneNumber";
                checkParameters.Add("@PhoneNumber", phone);
            }

            var result = await SQLHelper.ExecuteQueryAsync(checkQuery, checkParameters);

            if (result.Count > 0 && Convert.ToInt32(result[0]["UserCount"]) > 0)
            {
                // User already exists
                await Application.Current.MainPage.DisplayAlert("Error", "A user with this email or phone number already exists.", "OK");
                return false;
            }


            // Hash the password
            //string passwordHash = HashPassword(password);

            // User does not exist, proceed to create the account
            string insertQuery = "INSERT INTO Users (Email, PhoneNumber, FullName, UserType) VALUES (@Email, @PhoneNumber, @FullName, @UserType)";
            var insertParameters = new Dictionary<string, object>
            {
                { "@Email", email },
                { "@PhoneNumber", phone },
                { "@FullName", fullName },
                { "@UserType", "Referrer"}
            };

            int rowsAffected = await SQLHelper.ExecuteNonQueryAsync(insertQuery, insertParameters);

            if (rowsAffected > 0)
            {
                return true;
            }
            else
            {
                // Failed to create the account
                await Application.Current.MainPage.DisplayAlert("Error", "Failed to create the account. Please try again.", "OK");
                return false;
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions
            await Application.Current.MainPage.DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            return false;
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

                // Add some padding to ensure the entry is visible above the keyboard
                y -= 50;

                // Scroll to the calculated position
                await MainScrollView.ScrollToAsync(0, Math.Max(0, y), true);
            }
        }
    }

    private async void OnSignUpWithGoogleClicked(object sender, EventArgs e)
    {

    }
}