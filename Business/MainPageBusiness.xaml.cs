using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.ComponentModel;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.Communication;

namespace ReferralApp129
{
    public partial class MainPageBusiness : ContentPage
    {
        // Observable collections for binding to UI
        public ObservableCollection<CheckedInUser> CheckedInUsers { get; set; }
        public ObservableCollection<ActiveDeal> ActiveDeals { get; set; }

        private readonly LocationService _locationService;
        private bool _isInitialized = false;

        public MainPageBusiness(LocationService locationService)
        {
            InitializeComponent();
            _locationService = locationService;

            // Initialize collections
            CheckedInUsers = new ObservableCollection<CheckedInUser>();
            ActiveDeals = new ObservableCollection<ActiveDeal>();

            // Set binding context
            this.BindingContext = this;

            LoadDataAsync().ConfigureAwait(false);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (!_isInitialized)
            {
                _isInitialized = true;
            }
        }

        private async Task LoadDataAsync()
        {
            try
            {
                Console.WriteLine("Starting data load...");

                // Show loading overlay
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    LoadingOverlay.IsVisible = true;
                    MainContent.IsVisible = false;
                });

                // Load user data first
                Console.WriteLine("Loading user data...");
                await PopulateUserCard();
                Console.WriteLine("User data loaded.");

                // Load business data
                LoadDemoData();
                UpdateUI();

                // Hide loading overlay and show content
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    LoadingOverlay.IsVisible = false;
                    MainContent.IsVisible = true;
                    Console.WriteLine("Main content now visible");
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading data: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    LoadingOverlay.IsVisible = false;
                    MainContent.IsVisible = true;
                    await DisplayAlert("Error", "Unable to load content. Please try again.", "OK");
                });
            }
        }

        private async Task PopulateUserCard()
        {
            string email = Preferences.Get("UserEmail", string.Empty);
            await PopulateUserSessionAsync(email);
            // Set the label texts
            lblBusinessName.Text = UserSession.Instance.FullName;
            lblBusinessType.Text = $"Level: {GetLevel(UserSession.Instance.Level)}";

            try
            {
                var profilePictureSource = await GetProfilePictureAsync(email);
                imgBusinessProfile.Source = profilePictureSource;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load profile picture: {ex.Message}");
            }

            // Get location
            var location = await _locationService.GetLocationAsync();
            lblBusinessLocation.Text = $"Location: {location}";
        }

        public static async Task<bool> PopulateUserSessionAsync(string email)
        {
            try
            {
                string query = @"
            SELECT 
                UserID, Email, PhoneNumber, FullName, UserType, 
                ProfilePicture, Level, Address, 
                HoursOfOperation, Description, AdditionalInfo, 
                LastLoginDate, IsActive, EmailChangeDate, 
                PhoneNumberChangeDate, CreatedAt, UpdatedAt
            FROM Users
            WHERE Email = @Email";

                var parameters = new Dictionary<string, object>
                {
                    { "@Email", email }
                };

                var result = await SQLHelper.ExecuteQueryAsync(query, parameters);

                if (result.Count == 0)
                {
                    return false;
                }

                var userData = result[0];
                var userSession = UserSession.Instance;

                // Handle required fields
                userSession.UserID = Convert.ToInt32(userData["UserID"]);
                userSession.Email = userData["Email"].ToString();
                userSession.UserType = userData["UserType"].ToString();

                // Handle optional fields
                userSession.PhoneNumber = userData["PhoneNumber"]?.ToString();
                userSession.FullName = userData["FullName"]?.ToString();
                userSession.ProfilePicture = userData["ProfilePicture"] as byte[];
                userSession.Level = Convert.ToInt32(userData["Level"]);
                userSession.Address = userData["Address"]?.ToString();
                userSession.HoursOfOperation = userData["HoursOfOperation"]?.ToString();
                userSession.Description = userData["Description"]?.ToString();
                userSession.AdditionalInfo = userData["AdditionalInfo"]?.ToString();

                // Handle optional DateTime fields
                userSession.LastLoginDate = userData["LastLoginDate"] != DBNull.Value ?
                    Convert.ToDateTime(userData["LastLoginDate"]) : null;
                userSession.EmailChangeDate = userData["EmailChangeDate"] != DBNull.Value ?
                    Convert.ToDateTime(userData["EmailChangeDate"]) : null;
                userSession.PhoneNumberChangeDate = userData["PhoneNumberChangeDate"] != DBNull.Value ?
                    Convert.ToDateTime(userData["PhoneNumberChangeDate"]) : null;
                userSession.CreatedAt = Convert.ToDateTime(userData["CreatedAt"]);
                userSession.UpdatedAt = Convert.ToDateTime(userData["UpdatedAt"]);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error populating UserSession: {ex.Message}");
                return false;
            }
        }

        public static string GetLevel(int level)
        {
            return level switch
            {
                0 => "Experienced Brand Ambassador",
                _ => "Unknown"
            };
        }

        public async Task<ImageSource> GetProfilePictureAsync(string email)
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
                    ImageSource imageSource = ImageSource.FromStream(() => new MemoryStream(binaryData));
                    return imageSource;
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

        private void LoadDemoData()
        {
            // Load demo checked-in users
            CheckedInUsers.Clear();
            CheckedInUsers.Add(new CheckedInUser
            {
                UserId = 1,
                UserName = "John Smith",
                UserImage = "profile_icon.jpg",
                CheckInTime = "10:30 AM"
            });
            CheckedInUsers.Add(new CheckedInUser
            {
                UserId = 2,
                UserName = "Sarah Johnson",
                UserImage = "profile_icon.jpg",
                CheckInTime = "11:15 AM"
            });
            CheckedInUsers.Add(new CheckedInUser
            {
                UserId = 3,
                UserName = "Michael Davis",
                UserImage = "profile_icon.jpg",
                CheckInTime = "11:45 AM"
            });
            CheckedInUsers.Add(new CheckedInUser
            {
                UserId = 4,
                UserName = "Emma Wilson",
                UserImage = "profile_icon.jpg",
                CheckInTime = "12:10 PM"
            });
            CheckedInUsers.Add(new CheckedInUser
            {
                UserId = 5,
                UserName = "Robert Brown",
                UserImage = "profile_icon.jpg",
                CheckInTime = "12:30 PM"
            });

            // Load demo active deals
            ActiveDeals.Clear();
            ActiveDeals.Add(new ActiveDeal
            {
                DealId = 1,
                DealTitle = "Buy 1 Get 1 Free",
                DealDescription = "Buy any coffee and get one free of equal or lesser value",
                UsageCount = 37,
                ExpiryDate = DateTime.Now.AddDays(14)
            });
            ActiveDeals.Add(new ActiveDeal
            {
                DealId = 2,
                DealTitle = "20% Off Pastries",
                DealDescription = "Get 20% off any pastry with purchase of a medium or large coffee",
                UsageCount = 24,
                ExpiryDate = DateTime.Now.AddDays(7)
            });
            ActiveDeals.Add(new ActiveDeal
            {
                DealId = 3,
                DealTitle = "Loyalty Reward",
                DealDescription = "Free coffee after 10 purchases",
                UsageCount = 52,
                ExpiryDate = DateTime.Now.AddDays(30)
            });

            // Update stats
            lblVisitsCount.Text = "24";
            lblDealsRedeemedCount.Text = "12";
            lblNewCustomersCount.Text = "8";
            lblRevenueAmount.Text = "$1,240";
        }

        private void UpdateUI()
        {
            // Update checked-in users count
            lblCheckedInCount.Text = $"{CheckedInUsers.Count} customers";

            // Show/hide no items labels
            lblNoCheckedInUsers.IsVisible = CheckedInUsers.Count == 0;
            lblNoActiveDeals.IsVisible = ActiveDeals.Count == 0;
        }

        #region Event Handlers

        private async void OnCheckInUserTapped(object sender, EventArgs e)
        {
            // Navigate to check-in page
            // In a real app, you would navigate to a check-in page
            await DisplayAlert("Check-In Customer", "Navigate to check-in page", "OK");
        }

        private async void OnViewAllCheckedInTapped(object sender, EventArgs e)
        {
            // Navigate to all checked-in users page
            await DisplayAlert("View All", "Navigate to all checked-in users page", "OK");
        }

        private async void OnCompleteCheckInClicked(object sender, EventArgs e)
        {
            if (sender is Button button && button.CommandParameter is int userId)
            {
                bool confirm = await DisplayAlert("Complete Check-In",
                    "Are you sure you want to complete this check-in?", "Yes", "No");

                if (confirm)
                {
                    // Remove the user from the checked-in list
                    var userToRemove = CheckedInUsers.FirstOrDefault(u => u.UserId == userId);
                    if (userToRemove != null)
                    {
                        CheckedInUsers.Remove(userToRemove);
                        UpdateUI();
                    }
                }
            }
        }

        private async void OnCreateDealClicked(object sender, EventArgs e)
        {
            // Navigate to create deal page
            await DisplayAlert("Create Deal", "Navigate to create deal page", "OK");
        }

        private async void OnDealTapped(object sender, EventArgs e)
        {
            if (sender is Element element && element.BindingContext is ActiveDeal deal)
            {
                // Show deal details
                await DisplayAlert("Deal Details",
                    $"Title: {deal.DealTitle}\nDescription: {deal.DealDescription}\nUsage: {deal.UsageCount}\nExpires: {deal.ExpiryDate.ToShortDateString()}",
                    "OK");
            }
        }

        #endregion
    }

    #region Data Models

    // Model for checked-in users
    public class CheckedInUser
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserImage { get; set; }
        public string CheckInTime { get; set; }
    }

    // Model for active deals
    public class ActiveDeal
    {
        public int DealId { get; set; }
        public string DealTitle { get; set; }
        public string DealDescription { get; set; }
        public int UsageCount { get; set; }
        public DateTime ExpiryDate { get; set; }
    }

    #endregion
}