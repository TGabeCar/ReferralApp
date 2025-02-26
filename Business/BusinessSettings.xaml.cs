using System.Text.Json;

namespace ReferralApp128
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
            // Existing population code
            lblName.Text = UserSession.Instance.FullName;
            lblEmail.Text = email;
            txtBio.Text = UserSession.Instance.Description;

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
                await DisplayAlert("Success", "Business hours updated successfully", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", "Failed to save business hours", "OK");
                Console.WriteLine($"Error saving business hours: {ex.Message}");
            }
        }

        // Existing methods remain the same
        private async Task<ImageSource> GetProfilePictureAsync(string email)
        {
            // Existing implementation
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

        private void OnChangeProfilePictureClicked(object sender, EventArgs e)
        {
            // Implementation to be added
        }

        private void OnLogOutClicked(object sender, EventArgs e)
        {
            Preferences.Set("IsLoggedIn", false);
            Preferences.Clear("UserEmail");
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }

        private void OnDefaultClicked(object sender, EventArgs e)
        {
            // Implementation to be added
        }
        private async void OnMyDealsTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(RouteManager.MyDeals);
        }
    }
}