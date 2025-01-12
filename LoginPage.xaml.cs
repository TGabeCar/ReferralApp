using System.Security.Cryptography;

namespace ReferralApp106;

    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string emailPhone = EmailPhoneEntry.Text;
            string password = PasswordEntry.Text;

            if (string.IsNullOrEmpty(emailPhone) || string.IsNullOrEmpty(password))
            {
                await DisplayAlert("Error", "Please enter valid credentials", "OK");
                return;
            }

            try
            {
                // Query to fetch the stored PasswordHash for the given email or phone number
                string query = "SELECT PasswordHash FROM Users WHERE Email = @Email OR PhoneNumber = @PhoneNumber";
                var parameters = new Dictionary<string, object>
            {
                { "@Email", emailPhone },
                { "@PhoneNumber", emailPhone }
            };

                var result = await SQLHelper.ExecuteQueryAsync(query, parameters);

                if (result.Count == 0)
                {
                    // No user found with the provided email/phone
                    await DisplayAlert("Error", "Invalid credentials. Please try again.", "OK");
                    return;
                }

                // Retrieve the stored password hash
                string storedHash = result[0]["PasswordHash"].ToString();

                // Verify the password
                if (VerifyPassword(password, storedHash))
                {
                    // Successful login
                    Preferences.Set("IsLoggedIn", true); // Store login state
                    Application.Current.MainPage = new AppShell(); // Navigate to AppShell
                }
                else
                {
                    // Incorrect password
                    await DisplayAlert("Error", "Invalid credentials. Please try again.", "OK");
                }
            }
            catch (Exception ex)
            {
                // Handle any errors
                await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            // Decode the stored hash from Base64
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // Extract the salt (first 16 bytes)
            byte[] salt = new byte[16];
            Buffer.BlockCopy(hashBytes, 0, salt, 0, 16);

            // Hash the provided password using the same salt
            using (var deriveBytes = new Rfc2898DeriveBytes(password, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = deriveBytes.GetBytes(32);

                // Compare the resulting hash with the stored hash (last 32 bytes)
                for (int i = 0; i < 32; i++)
                {
                    if (hash[i] != hashBytes[i + 16])
                    {
                        return false; // Hash mismatch
                    }
                }
            }

            return true; // Hashes match
        }

        private async void OnSignUpClicked(object sender, EventArgs e)
        {
            // Navigate to the Registration page
            await Navigation.PushAsync(new Registration());
        }
}

