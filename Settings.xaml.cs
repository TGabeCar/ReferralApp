namespace ReferralApp123
{
    public partial class Settings : ContentPage
    {
        string email = string.Empty;

        public Settings()
        {
            InitializeComponent();
            email = UserSession.Instance.Email;
            PopulateAsync();
        }

        private async void PopulateAsync()
        {
            // Set the text fields
            lblName.Text = UserSession.Instance.FullName;
            lblEmail.Text = email;

            // Load the profile picture
            try
            {
                var profilePictureSource = await GetProfilePictureAsync(email);
                if (profilePictureSource != null)
                {
                    // Update the Image source in the Frame
                    var imageControl = this.FindByName<Image>("ProfileImage");
                    if (imageControl != null)
                    {
                        imageControl.Source = profilePictureSource;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load profile picture: {ex.Message}");
                // Keep the default dotnet_bot.png as fallback
            }
        }

        private async Task<ImageSource> GetProfilePictureAsync(string email)
        {
            string query = "SELECT ProfilePicture FROM Users WHERE Email = @Email";
            var parameters = new Dictionary<string, object>
            {
                { "@Email", email }
            };

            try
            {
                var result = await SQLHelper.ExecuteQueryAsync(query, parameters);

                if (result.Count > 0 && result[0].TryGetValue("ProfilePicture", out object? profilePictureData) && profilePictureData != DBNull.Value)
                {
                    byte[] binaryData = (byte[])profilePictureData;
                    return ImageSource.FromStream(() => new MemoryStream(binaryData));
                }
                else
                {
                    throw new Exception("Profile picture not found for the given email.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching profile picture: {ex.Message}");
                throw;
            }
        }

        private async void OnChangeProfilePictureClicked(object sender, EventArgs e)
        {
            // Add profile picture changing logic here
        }

        private void OnLogOutClicked(object sender, EventArgs e)
        {
            Preferences.Set("IsLoggedIn", false);
            Preferences.Clear("UserEmail");
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }

        private void OnDefaultClicked(object sender, EventArgs e)
        {
            // Add your logic here
        }
    }
}