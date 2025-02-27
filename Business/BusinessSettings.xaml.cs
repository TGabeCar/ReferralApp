using System.Text.Json;
using Microsoft.Maui.Storage;

namespace ReferralApp129
{
    public partial class BusinessSettings : ContentPage
    {
        private readonly string[] DaysOfWeek = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        string email = string.Empty;

        public BusinessSettings()
        {
            InitializeComponent();
            email = UserSession.Instance.Email;
            PopulateAsync();
        }

        private async void PopulateAsync()
        {
            // Set the user information
            lblName.Text = UserSession.Instance.FullName;
            lblEmail.Text = email;
            txtBio.Text = UserSession.Instance.Description;

            // Load notification settings
            LoadNotificationSettings();

            // Load business hours
            await LoadBusinessHoursAsync();

            // Load profile picture
            try
            {
                var profilePictureSource = await GetProfilePictureAsync(email);
                if (profilePictureSource != null)
                {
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
            }
        }

        private void LoadNotificationSettings()
        {
            // Load saved settings from preferences with defaults
            var businessAccount = Preferences.Get("BusinessAccountNotifications", true);
            var developerAccount = Preferences.Get("DeveloperAccountNotifications", true);
            var sounds = Preferences.Get("SoundsEnabled", true);
            var vibration = Preferences.Get("VibrationEnabled", true);
            var emailNotifications = Preferences.Get("EmailNotificationsEnabled", true);

            // Set the switch values
            BusinessAccountSwitch.IsToggled = businessAccount;
            DeveloperAccountSwitch.IsToggled = developerAccount;
            SoundsSwitch.IsToggled = sounds;
            VibrationSwitch.IsToggled = vibration;
            EmailNotificationsSwitch.IsToggled = emailNotifications;

            // Set up change handlers
            BusinessAccountSwitch.Toggled += OnNotificationSettingChanged;
            DeveloperAccountSwitch.Toggled += OnNotificationSettingChanged;
            SoundsSwitch.Toggled += OnNotificationSettingChanged;
            VibrationSwitch.Toggled += OnNotificationSettingChanged;
            EmailNotificationsSwitch.Toggled += OnNotificationSettingChanged;
        }

        private void OnNotificationSettingChanged(object sender, ToggledEventArgs e)
        {
            if (sender is Switch switchControl)
            {
                switch (switchControl.AutomationId)
                {
                    case "BusinessAccountSwitch":
                        Preferences.Set("BusinessAccountNotifications", e.Value);
                        break;
                    case "DeveloperAccountSwitch":
                        Preferences.Set("DeveloperAccountNotifications", e.Value);
                        break;
                    case "SoundsSwitch":
                        Preferences.Set("SoundsEnabled", e.Value);
                        break;
                    case "VibrationSwitch":
                        Preferences.Set("VibrationEnabled", e.Value);
                        break;
                    case "EmailNotificationsSwitch":
                        Preferences.Set("EmailNotificationsEnabled", e.Value);
                        break;
                }
            }
        }

        private async Task LoadBusinessHoursAsync()
        {
            try
            {
                string query = "SELECT HoursOfOperation FROM Users WHERE Email = @Email";
                var parameters = new Dictionary<string, object>
                {
                    { "@Email", email }
                };

                var result = await SQLHelper.ExecuteQueryAsync(query, parameters);
                if (result.Count > 0 && result[0].TryGetValue("HoursOfOperation", out object? hoursData) && hoursData != null)
                {
                    string hoursString = hoursData.ToString();
                    string[] hours = hoursString.Split(';');

                    for (int i = 0; i < DaysOfWeek.Length && i < hours.Length; i++)
                    {
                        string day = DaysOfWeek[i].ToLower();
                        Entry openEntry = (Entry)FindByName($"{day}Open");
                        Entry closeEntry = (Entry)FindByName($"{day}Close");
                        Switch closedSwitch = (Switch)FindByName($"{day}Closed");

                        if (openEntry != null && closeEntry != null && closedSwitch != null)
                        {
                            if (string.IsNullOrEmpty(hours[i]) || hours[i] == "Closed")
                            {
                                closedSwitch.IsToggled = true;
                                openEntry.IsEnabled = false;
                                closeEntry.IsEnabled = false;
                            }
                            else
                            {
                                string[] times = hours[i].Split(" - ");
                                if (times.Length == 2)
                                {
                                    openEntry.Text = times[0];
                                    closeEntry.Text = times[1];
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Failed to load business hours", "OK");
                Console.WriteLine($"Error loading business hours: {ex.Message}");
            }
        }

        private void OnHoursButtonClicked(object sender, EventArgs e)
        {
            hoursEditStack.IsVisible = !hoursEditStack.IsVisible;
            hoursArrow.Text = hoursEditStack.IsVisible ? "\u25B2" : "\u25BC";
        }

        private void OnDayClosed(object sender, ToggledEventArgs e)
        {
            if (sender is Switch switchControl)
            {
                string day = switchControl.AutomationId?.Replace("Closed", "").ToLower() ?? "";
                Entry openEntry = (Entry)FindByName($"{day}Open");
                Entry closeEntry = (Entry)FindByName($"{day}Close");

                if (openEntry != null && closeEntry != null)
                {
                    openEntry.IsEnabled = !e.Value;
                    closeEntry.IsEnabled = !e.Value;

                    if (e.Value)
                    {
                        openEntry.Text = string.Empty;
                        closeEntry.Text = string.Empty;
                    }
                }
            }
        }

        private async Task SaveBioAsync()
        {
            try
            {
                string query = "UPDATE Users SET Description = @Description WHERE Email = @Email";
                var parameters = new Dictionary<string, object>
                {
                    { "@Description", txtBio.Text ?? string.Empty },
                    { "@Email", email }
                };

                await SQLHelper.ExecuteNonQueryAsync(query, parameters);

                // Update user session
                UserSession.Instance.Description = txtBio.Text ?? string.Empty;

                await DisplayAlert("Success", "Bio updated successfully", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Failed to save bio", "OK");
                Console.WriteLine($"Error saving bio: {ex.Message}");
            }
        }

        private async void OnBioSaveClicked(object sender, EventArgs e)
        {
            await SaveBioAsync();
        }

        private async void OnSaveHoursClicked(object sender, EventArgs e)
        {
            try
            {
                List<string> hours = new List<string>();

                for (int i = 0; i < DaysOfWeek.Length; i++)
                {
                    string day = DaysOfWeek[i].ToLower();
                    Switch closedSwitch = (Switch)FindByName($"{day}Closed");

                    if (closedSwitch != null && closedSwitch.IsToggled)
                    {
                        hours.Add("Closed");
                    }
                    else
                    {
                        Entry openEntry = (Entry)FindByName($"{day}Open");
                        Entry closeEntry = (Entry)FindByName($"{day}Close");

                        if (openEntry == null || closeEntry == null ||
                            string.IsNullOrWhiteSpace(openEntry.Text) ||
                            string.IsNullOrWhiteSpace(closeEntry.Text))
                        {
                            await DisplayAlert("Error", $"Please enter both open and close times for {DaysOfWeek[i]}", "OK");
                            return;
                        }

                        hours.Add($"{openEntry.Text} - {closeEntry.Text}");
                    }
                }

                string hoursString = string.Join(";", hours);
                string query = "UPDATE Users SET HoursOfOperation = @Hours WHERE Email = @Email";
                var parameters = new Dictionary<string, object>
                {
                    { "@Hours", hoursString },
                    { "@Email", email }
                };

                await SQLHelper.ExecuteNonQueryAsync(query, parameters);

                // Update user session
                UserSession.Instance.HoursOfOperation = hoursString;

                await DisplayAlert("Success", "Business hours updated successfully", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Failed to save business hours", "OK");
                Console.WriteLine($"Error saving business hours: {ex.Message}");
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
                // Reset notification settings
                Preferences.Set("BusinessAccountNotifications", true);
                Preferences.Set("DeveloperAccountNotifications", true);
                Preferences.Set("SoundsEnabled", true);
                Preferences.Set("VibrationEnabled", true);
                Preferences.Set("EmailNotificationsEnabled", true);

                // Reload settings
                LoadNotificationSettings();

                await DisplayAlert("Settings Restored", "All settings have been restored to default values", "OK");
            }
        }

        private async void OnMyDealsTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(RouteManager.MyDeals);
        }

        private async void OnAnalyticsTapped(object sender, EventArgs e)
        {
            // Navigate to analytics page in future implementation
            await DisplayAlert("Business Analytics", "This feature will be available in a future update.", "OK");
        }
    }
}