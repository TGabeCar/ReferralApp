using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.ComponentModel;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.Communication;

namespace ReferralApp129
{
    public partial class UserStats : ContentPage
    {
        // Observable collections for binding to UI
        public ObservableCollection<TopReferrer> TopReferrers { get; set; }
        public ObservableCollection<DealPerformanceData> DealPerformance { get; set; }
        public ObservableCollection<RecentTransaction> RecentTransactions { get; set; }

        private readonly LocationService _locationService;
        private bool _isInitialized = false;
        private string _currentTimeFrame = "30"; // Default to 30 days

        public UserStats(LocationService locationService)
        {
            InitializeComponent();
            _locationService = locationService;

            // Initialize collections
            TopReferrers = new ObservableCollection<TopReferrer>();
            DealPerformance = new ObservableCollection<DealPerformanceData>();
            RecentTransactions = new ObservableCollection<RecentTransaction>();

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

                // Load statistics data
                LoadDemoData(_currentTimeFrame);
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

        private void LoadDemoData(string timeFrame)
        {
            // Load stats based on selected time frame
            switch (timeFrame)
            {
                case "30":
                    lblDealsSent.Text = "487";
                    lblDealsRedeemed.Text = "215";
                    lblConversionRate.Text = "44.1%";
                    lblReferralFees.Text = "$645.00";
                    break;
                case "90":
                    lblDealsSent.Text = "1243";
                    lblDealsRedeemed.Text = "578";
                    lblConversionRate.Text = "46.5%";
                    lblReferralFees.Text = "$1,734.00";
                    break;
                case "all":
                    lblDealsSent.Text = "2987";
                    lblDealsRedeemed.Text = "1359";
                    lblConversionRate.Text = "45.5%";
                    lblReferralFees.Text = "$4,077.00";
                    break;
            }

            // Top Referrers
            LoadTopReferrers(timeFrame);

            // Deal Performance
            LoadDealPerformance(timeFrame);

            // Recent Transactions
            LoadRecentTransactions(timeFrame);
        }

        private void LoadTopReferrers(string timeFrame)
        {
            TopReferrers.Clear();

            // In a real implementation, this would be fetched from SQL database with a query like:
            // SELECT UserId, FullName, COUNT(DealRedemptions.Id) as Redeemed, SUM(ReferralFee) as Earned
            // FROM Users
            // JOIN DealRedemptions ON Users.UserId = DealRedemptions.ReferrerId
            // WHERE DealRedemptions.RedeemedDate > @StartDate
            // GROUP BY UserId, FullName
            // ORDER BY Redeemed DESC
            // LIMIT 10

            TopReferrers.Add(new TopReferrer { Rank = 1, UserName = "John Smith", RedeemedCount = 42, AmountEarned = 126.00m });
            TopReferrers.Add(new TopReferrer { Rank = 2, UserName = "Maria Garcia", RedeemedCount = 38, AmountEarned = 114.00m });
            TopReferrers.Add(new TopReferrer { Rank = 3, UserName = "David Lee", RedeemedCount = 31, AmountEarned = 93.00m });
            TopReferrers.Add(new TopReferrer { Rank = 4, UserName = "Sarah Johnson", RedeemedCount = 27, AmountEarned = 81.00m });
            TopReferrers.Add(new TopReferrer { Rank = 5, UserName = "Michael Brown", RedeemedCount = 24, AmountEarned = 72.00m });
            TopReferrers.Add(new TopReferrer { Rank = 6, UserName = "Jessica Davis", RedeemedCount = 18, AmountEarned = 54.00m });
            TopReferrers.Add(new TopReferrer { Rank = 7, UserName = "Robert Wilson", RedeemedCount = 15, AmountEarned = 45.00m });
            TopReferrers.Add(new TopReferrer { Rank = 8, UserName = "Emily Martinez", RedeemedCount = 11, AmountEarned = 33.00m });
            TopReferrers.Add(new TopReferrer { Rank = 9, UserName = "Daniel Taylor", RedeemedCount = 9, AmountEarned = 27.00m });
        }

        private void LoadDealPerformance(string timeFrame)
        {
            DealPerformance.Clear();

            // In a real implementation, this would be fetched from SQL database
            DealPerformance.Add(new DealPerformanceData
            {
                DealTitle = "Buy 1 Get 1 Free",
                Status = "Active",
                StatusColor = "#4CAF50", // Green
                SentCount = 187,
                RedeemedCount = 95,
                ConversionRate = "50.8%",
                CompletionRate = 0.65
            });

            DealPerformance.Add(new DealPerformanceData
            {
                DealTitle = "20% Off Pastries",
                Status = "Active",
                StatusColor = "#4CAF50", // Green
                SentCount = 156,
                RedeemedCount = 68,
                ConversionRate = "43.6%",
                CompletionRate = 0.45
            });

            DealPerformance.Add(new DealPerformanceData
            {
                DealTitle = "Loyalty Reward",
                Status = "Active",
                StatusColor = "#4CAF50", // Green
                SentCount = 144,
                RedeemedCount = 52,
                ConversionRate = "36.1%",
                CompletionRate = 0.32
            });

            DealPerformance.Add(new DealPerformanceData
            {
                DealTitle = "15% Off First Order",
                Status = "Expired",
                StatusColor = "#F44336", // Red
                SentCount = 238,
                RedeemedCount = 87,
                ConversionRate = "36.6%",
                CompletionRate = 1.0
            });
        }

        private void LoadRecentTransactions(string timeFrame)
        {
            RecentTransactions.Clear();

            // In a real implementation, this would be fetched from SQL database
            RecentTransactions.Add(new RecentTransaction
            {
                ReferrerId = 1,
                ReferrerName = "John Smith",
                DealName = "Buy 1 Get 1 Free",
                TransactionDate = "Today, 2:45 PM",
                FeePaid = 3.00m
            });

            RecentTransactions.Add(new RecentTransaction
            {
                ReferrerId = 2,
                ReferrerName = "Maria Garcia",
                DealName = "20% Off Pastries",
                TransactionDate = "Today, 12:30 PM",
                FeePaid = 3.00m
            });

            RecentTransactions.Add(new RecentTransaction
            {
                ReferrerId = 3,
                ReferrerName = "Sarah Johnson",
                DealName = "Buy 1 Get 1 Free",
                TransactionDate = "Today, 11:15 AM",
                FeePaid = 3.00m
            });

            RecentTransactions.Add(new RecentTransaction
            {
                ReferrerId = 1,
                ReferrerName = "John Smith",
                DealName = "Loyalty Reward",
                TransactionDate = "Yesterday, 5:20 PM",
                FeePaid = 3.00m
            });

            RecentTransactions.Add(new RecentTransaction
            {
                ReferrerId = 4,
                ReferrerName = "David Lee",
                DealName = "Buy 1 Get 1 Free",
                TransactionDate = "Yesterday, 3:10 PM",
                FeePaid = 3.00m
            });

            RecentTransactions.Add(new RecentTransaction
            {
                ReferrerId = 5,
                ReferrerName = "Michael Brown",
                DealName = "20% Off Pastries",
                TransactionDate = "Yesterday, 1:45 PM",
                FeePaid = 3.00m
            });
        }

        private void UpdateUI()
        {
            // Update any UI elements based on the loaded data
            // This method can be expanded as needed
        }

        #region Event Handlers

        private async void OnTimeFrameSelected(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                string timeFrame = button.CommandParameter?.ToString() ?? "30";

                // Update button styles
                foreach (var child in ((Grid)((Frame)button.Parent.Parent).Content).Children)
                {
                    if (child is Button btn)
                    {
                        if (btn == button)
                        {
                            btn.BackgroundColor = Color.Parse("#532cd4");
                            btn.TextColor = Colors.White;
                        }
                        else
                        {
                            btn.BackgroundColor = Color.Parse("#f0f0f0");
                            btn.TextColor = Color.Parse("#532cd4");
                        }
                    }
                }

                // Save selected time frame
                _currentTimeFrame = timeFrame;

                // Update data
                LoadDemoData(timeFrame);
            }
        }

        private async void OnViewAllTransactionsTapped(object sender, EventArgs e)
        {
            // Navigate to transactions page
            await DisplayAlert("View All Transactions", "Navigate to all transactions page", "OK");
        }

        #endregion
    }

    #region Data Models

    // Model for top referrers
    public class TopReferrer
    {
        public int Rank { get; set; }
        public string UserName { get; set; }
        public int RedeemedCount { get; set; }
        public decimal AmountEarned { get; set; }
    }

    // Model for deal performance data
    public class DealPerformanceData
    {
        public string DealTitle { get; set; }
        public string Status { get; set; }
        public string StatusColor { get; set; }
        public int SentCount { get; set; }
        public int RedeemedCount { get; set; }
        public string ConversionRate { get; set; }
        public double CompletionRate { get; set; } // Value between 0-1 for progress bar
    }

    // Model for recent transactions
    public class RecentTransaction
    {
        public int ReferrerId { get; set; }
        public string ReferrerName { get; set; }
        public string DealName { get; set; }
        public string TransactionDate { get; set; }
        public decimal FeePaid { get; set; }
    }

    #endregion
}