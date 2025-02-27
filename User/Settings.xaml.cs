using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace ReferralApp129
{
    public partial class Settings : ContentPage
    {
        string email = string.Empty;

        // Settings state variables
        private bool _areNotificationsEnabled = true;
        private bool _isSoundEnabled = true;
        private bool _isVibrationEnabled = true;
        private bool _areEmailNotificationsEnabled = true;
        private bool _showActivity = true;
        private bool _autoFavorite = false;
        private string _currentLanguage = "English";

        public Settings()
        {
            InitializeComponent();
            email = UserSession.Instance.Email;
            LoadSettingsAsync();
        }

        // The setup method is no longer needed as gesture recognizers are now added directly in XAML
        private void SetupGestureRecognizers()
        {
            // No setup needed anymore
        }

        private async void LoadSettingsAsync()
        {
            await PopulateAsync();
            LoadSavedSettings();
        }

        private async Task PopulateAsync()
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

        private void LoadSavedSettings()
        {
            // Load saved settings from preferences
            _areNotificationsEnabled = Preferences.Get("PushNotifications", true);
            PushNotificationsSwitch.IsToggled = _areNotificationsEnabled;

            _isSoundEnabled = Preferences.Get("Sounds", true);
            SoundsSwitch.IsToggled = _isSoundEnabled;

            _isVibrationEnabled = Preferences.Get("Vibration", true);
            VibrationSwitch.IsToggled = _isVibrationEnabled;

            _areEmailNotificationsEnabled = Preferences.Get("EmailNotifications", true);
            EmailNotificationsSwitch.IsToggled = _areEmailNotificationsEnabled;

            _showActivity = Preferences.Get("ShowActivity", true);
            ShowActivitySwitch.IsToggled = _showActivity;

            _autoFavorite = Preferences.Get("AutoFavorite", false);
            AutoFavoriteSwitch.IsToggled = _autoFavorite;

            _currentLanguage = Preferences.Get("Language", "English");

            // Update UI based on loaded settings
            UpdateUIBasedOnSettings();
        }

        private void UpdateUIBasedOnSettings()
        {
            // Enable/disable dependent controls based on settings
            SoundsSwitch.IsEnabled = _areNotificationsEnabled;
            VibrationSwitch.IsEnabled = _areNotificationsEnabled;

            // Update the UI to reflect current settings
            if (!_areNotificationsEnabled)
            {
                SoundsSwitch.Opacity = 0.5;
                VibrationSwitch.Opacity = 0.5;
            }
            else
            {
                SoundsSwitch.Opacity = 1.0;
                VibrationSwitch.Opacity = 1.0;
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
            try
            {
                var options = new PickOptions
                {
                    PickerTitle = "Select a profile picture",
                    FileTypes = FilePickerFileType.Images
                };

                var result = await FilePicker.PickAsync(options);
                if (result != null)
                {
                    // Show loading indicator
                    LoadingFrame.IsVisible = true;

                    // Read the file
                    var stream = await result.OpenReadAsync();
                    byte[] imageData;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        await stream.CopyToAsync(ms);
                        imageData = ms.ToArray();
                    }

                    // Update the profile picture in database
                    await UpdateProfilePictureAsync(email, imageData);

                    // Update the UI
                    var imageSource = ImageSource.FromStream(() => new MemoryStream(imageData));
                    ProfileImage.Source = imageSource;

                    // Hide loading indicator
                    LoadingFrame.IsVisible = false;

                    await DisplayAlert("Success", "Profile picture updated successfully.", "OK");
                }
            }
            catch (Exception ex)
            {
                // Hide loading indicator
                LoadingFrame.IsVisible = false;
                await DisplayAlert("Error", $"Failed to update profile picture: {ex.Message}", "OK");
            }
        }

        private async Task UpdateProfilePictureAsync(string email, byte[] imageData)
        {
            string query = "UPDATE Users SET ProfilePicture = @ProfilePicture WHERE Email = @Email";
            var parameters = new Dictionary<string, object>
            {
                { "@Email", email },
                { "@ProfilePicture", imageData }
            };

            try
            {
                await SQLHelper.ExecuteNonQueryAsync(query, parameters);

                // Update UserSession if needed
                UserSession.Instance.ProfilePicture = imageData;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating profile picture: {ex.Message}");
                throw;
            }
        }

        #region Setting Toggle Handlers

        private void OnNotificationToggled(object sender, ToggledEventArgs e)
        {
            _areNotificationsEnabled = e.Value;
            Preferences.Set("PushNotifications", _areNotificationsEnabled);

            // Update dependent controls
            UpdateUIBasedOnSettings();
        }

        private void OnSoundToggled(object sender, ToggledEventArgs e)
        {
            _isSoundEnabled = e.Value;
            Preferences.Set("Sounds", _isSoundEnabled);
        }

        private void OnVibrationToggled(object sender, ToggledEventArgs e)
        {
            _isVibrationEnabled = e.Value;
            Preferences.Set("Vibration", _isVibrationEnabled);
        }

        private void OnEmailNotificationsToggled(object sender, ToggledEventArgs e)
        {
            _areEmailNotificationsEnabled = e.Value;
            Preferences.Set("EmailNotifications", _areEmailNotificationsEnabled);
        }

        private void OnShowActivityToggled(object sender, ToggledEventArgs e)
        {
            _showActivity = e.Value;
            Preferences.Set("ShowActivity", _showActivity);
        }

        private void OnAutoFavoriteToggled(object sender, ToggledEventArgs e)
        {
            _autoFavorite = e.Value;
            Preferences.Set("AutoFavorite", _autoFavorite);
        }

        #endregion

        #region Navigation Handlers

        private async void OnEditProfileClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Edit Profile", "Navigate to profile editing page", "OK");
            // In a real implementation, navigate to edit profile page
            // await Shell.Current.GoToAsync("EditProfilePage");
        }

        private async void OnChangePasswordClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Change Password", "Navigate to password change page", "OK");
            // In a real implementation, navigate to change password page
            // await Shell.Current.GoToAsync("ChangePasswordPage");
        }

        private async void OnLanguageClicked(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet("Select Language", "Cancel", null, "English", "Spanish", "French", "German", "Chinese", "Japanese");

            if (action != null && action != "Cancel")
            {
                _currentLanguage = action;
                Preferences.Set("Language", _currentLanguage);

                // In a real app, you would update the app's culture/language here
                await DisplayAlert("Language Changed", $"App language changed to {_currentLanguage}", "OK");
            }
        }

        private async void OnLinkedAccountsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Linked Accounts", "Manage your linked social accounts", "OK");
            // Navigate to linked accounts page
        }

        private async void OnPaymentMethodsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Payment Methods", "Manage your payment methods for receiving referral fees", "OK");
            // Navigate to payment methods page
        }

        private async void OnPrivacySettingsClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Privacy Settings", "Manage your privacy settings", "OK");
            // Navigate to privacy settings page
        }

        private async void OnTermsPoliciesClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Terms & Policies", "View app terms and policies", "OK");
            // Navigate to terms page
        }

        private async void OnHelpSupportClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Help & Support", "Get help with the app", "OK");
            // Navigate to help center
        }

        private async void OnAboutClicked(object sender, EventArgs e)
        {
            await DisplayAlert("About", "ReferralApp v1.0.0\n\nCreated by Your Company\n© 2025 All Rights Reserved", "OK");
        }

        private async void OnRateAppClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Rate App", "Please rate our app on the app store!", "OK");
            // In a real implementation, open the app store rating page
        }

        #endregion

        private async void OnLogOutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Log Out", "Are you sure you want to log out?", "Yes", "No");

            if (confirm)
            {
                Preferences.Set("IsLoggedIn", false);
                Preferences.Clear("UserEmail");
                Application.Current.MainPage = new NavigationPage(new LoginPage());
            }
        }

        private async void OnDefaultClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Restore Defaults", "Are you sure you want to restore all settings to default values?", "Yes", "No");

            if (confirm)
            {
                // Reset all settings to defaults
                Preferences.Set("PushNotifications", true);
                Preferences.Set("Sounds", true);
                Preferences.Set("Vibration", true);
                Preferences.Set("EmailNotifications", true);
                Preferences.Set("ShowActivity", true);
                Preferences.Set("AutoFavorite", false);
                Preferences.Set("Language", "English");

                // Reload settings
                LoadSavedSettings();

                await DisplayAlert("Settings Restored", "All settings have been restored to default values", "OK");
            }
        }
    }
}