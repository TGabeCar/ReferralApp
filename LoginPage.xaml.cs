using System.Security.Cryptography;
using static Microsoft.Maui.ApplicationModel.Permissions;

namespace ReferralApp110;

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

                //// Update email verification status in your database if you need to track it
                //string updateQuery = "UPDATE Users SET IsEmailVerified = 1 WHERE Email = @Email";
                //var parameters = new Dictionary<string, object>
                //{
                //    { "@Email", email },
                //};
                //await SQLHelper.ExecuteNonQueryAsync(updateQuery, parameters);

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
                //Application.Current.MainPage = new AppShell();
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


    //private async void OnLoginClicked(object sender, EventArgs e)
    //{
    //    string email = EmailEntry.Text;
    //    string password = PasswordEntry.Text;

    //    if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
    //    {
    //        await DisplayAlert("Error", "Please enter valid credentials", "OK");
    //        return;
    //    }

    //    try
    //    {
    //        // Query to fetch the stored PasswordHash for the given email or phone number
    //        string query = "SELECT PasswordHash FROM Users WHERE Email = @Email";
    //        var parameters = new Dictionary<string, object>
    //        {
    //            { "@Email", email }
    //        };

    //        var result = await SQLHelper.ExecuteQueryAsync(query, parameters);

    //        if (result.Count == 0)
    //        {
    //            // No user found with the provided email/phone
    //            await DisplayAlert("Error", "Invalid credentials. Please try again.", "OK");
    //            return;
    //        }

    //        // Retrieve the stored password hash
    //        string storedHash = result[0]["PasswordHash"].ToString();

    //        // Verify the password
    //        if (VerifyPassword(password, storedHash))
    //        {
    //            var firebaseHelper = new FirebaseHelper();
    //            bool isVerified = await firebaseHelper.IsEmailVerified(email, password);
    //            if (isVerified)
    //            {
    //                // User does not exist, proceed to create the account
    //                string updateQuery = "UPDATE Users SET IsEmailVerified = 1 WHERE Email = @Email";
    //                var insertParameters = new Dictionary<string, object>
    //                {
    //                    { "@Email", email },
    //                };

    //                await SQLHelper.ExecuteNonQueryAsync(updateQuery, insertParameters);

    //                // Successful login
    //                Preferences.Set("IsLoggedIn", true); // Store login state
    //                Application.Current.MainPage = new AppShell(); // Navigate to AppShell
    //            }
    //            else
    //            {
    //                // Email not verified
    //                await DisplayAlert("Error", "Please verify your email before logging in.", "OK");
    //            }
    //    }
    //        else
    //        {
    //            // Incorrect password
    //            await DisplayAlert("Error", "Invalid credentials. Please try again.", "OK");
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        // Handle any errors
    //        await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
    //    }
    //}

    //    private bool VerifyPassword(string password, string storedHash)
    //    {
    //        // Decode the stored hash from Base64
    //        byte[] hashBytes = Convert.FromBase64String(storedHash);

    //        // Extract the salt (first 16 bytes)
    //        byte[] salt = new byte[16];
    //        Buffer.BlockCopy(hashBytes, 0, salt, 0, 16);

    //        // Hash the provided password using the same salt
    //        using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
    //        {
    //            byte[] hash = deriveBytes.GetBytes(32);

    //            // Compare the resulting hash with the stored hash (last 32 bytes)
    //            for (int i = 0; i < 32; i++)
    //            {
    //                if (hash[i] != hashBytes[i + 16])
    //                {
    //                    return false; // Hash mismatch
    //                }
    //            }
    //        }
    //        return true; // Hashes match
    //    }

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
}

