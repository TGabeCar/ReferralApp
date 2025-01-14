using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace ReferralApp108;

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
            string checkQuery = "SELECT COUNT(*) AS UserCount FROM Users WHERE Email = @Email OR PhoneNumber = @PhoneNumber";
            var checkParameters = new Dictionary<string, object>
            {
                { "@Email", email },
                { "@PhoneNumber", phone }
            };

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
                // Account creation successful
                //await Application.Current.MainPage.DisplayAlert("Success", "Account created successfully.", "OK");
                //var firebaseHelper = new FirebaseHelper();
                //var idToken = await firebaseHelper.CreateUserAsync(email, password);
                //await firebaseHelper.SendVerificationEmail(idToken);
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

    //Hash the password using a salt and PBKDF2
    //private string HashPassword(string password)
    //{
    //    using (var rng = new RNGCryptoServiceProvider())
    //    using (var deriveBytes = new Rfc2898DeriveBytes(password, 16, 10000, HashAlgorithmName.SHA256))
    //    {
    //        byte[] salt = new byte[16];
    //        rng.GetBytes(salt);

    //        deriveBytes.Salt = salt;
    //        byte[] hash = deriveBytes.GetBytes(32);

    //        // Combine the salt and the hash into a single string
    //        var hashBytes = new byte[48];
    //        Buffer.BlockCopy(salt, 0, hashBytes, 0, 16);
    //        Buffer.BlockCopy(hash, 0, hashBytes, 16, 32);

    //        return Convert.ToBase64String(hashBytes);
    //    }
    //}


    // Mock method to send email verification (replace with actual email API)
    private async Task SendEmailVerification(string email)
    {
        // Logic to send email verification using an API (e.g., SendGrid, Firebase, etc.)
        await Task.Delay(500);  // Simulating async email sending
    }
    private async void OnSignUpWithGoogleClicked(object sender, EventArgs e)
    {

    }
}