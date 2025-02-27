using Microsoft.Maui;
using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel.Communication;
using System.ComponentModel;

namespace ReferralApp129
{
    public partial class MainPage : ContentPage
    {
        private readonly LocationService _locationService;
        private readonly CompanyService _companyService;

        public ObservableCollection<Company> VisitItems { get; private set; }
        public ObservableCollection<Company> FavoriteCompanies { get; private set; }

        // New collections for the enhanced features
        public ObservableCollection<TrendingDeal> TrendingDeals { get; private set; }
        public ObservableCollection<ActivityItem> RecentActivities { get; private set; }

        private bool _isInitialized = false;

        public MainPage(LocationService locationService, CompanyService companyService)
        {
            InitializeComponent();
            _locationService = locationService;
            _companyService = companyService;

            // Initialize collections
            VisitItems = new ObservableCollection<Company>();
            FavoriteCompanies = new ObservableCollection<Company>();

            // Initialize new collections
            TrendingDeals = new ObservableCollection<TrendingDeal>();
            RecentActivities = new ObservableCollection<ActivityItem>();

            BindingContext = this;

            LoadDataAsync().ConfigureAwait(false);

            // Subscribe to favorites changed messages from all possible sources
            MessagingCenter.Subscribe<CompanyDetails, int>(this, "FavoritesChanged", async (sender, companyId) =>
            {
                Console.WriteLine($"MainPage received FavoritesChanged from CompanyDetails for company {companyId}");
                await LoadFavorites();
            });

            MessagingCenter.Subscribe<CompanyBrowser, int>(this, "FavoritesChanged", async (sender, companyId) =>
            {
                Console.WriteLine($"MainPage received FavoritesChanged from CompanyBrowser for company {companyId}");
                await LoadFavorites();
            });

            MessagingCenter.Subscribe<MainPage, int>(this, "FavoritesChanged", async (sender, companyId) =>
            {
                Console.WriteLine($"MainPage received FavoritesChanged from MainPage for company {companyId}");
                await LoadFavorites();
            });
            MessagingCenter.Subscribe<CompanyDetails>(this, "RecentsChanged", async (sender) =>
            {
                Console.WriteLine($"MainPage received RecentsChanged from CompanyDetails");
                await LoadRecents();
            });
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            MessagingCenter.Unsubscribe<CompanyDetails, int>(this, "FavoritesChanged");
            MessagingCenter.Unsubscribe<CompanyBrowser, int>(this, "FavoritesChanged");
            MessagingCenter.Unsubscribe<MainPage, int>(this, "FavoritesChanged");
            MessagingCenter.Unsubscribe<CompanyDetails>(this, "RecentsChanged");
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (!_isInitialized)
            {
                _isInitialized = true;
            }
            else
            {
                // Update both collections when returning to the page
                await Task.WhenAll(
                    LoadFavorites(),
                    LoadRecents(),
                    LoadTrendingDeals(),
                    LoadRecentActivities()
                );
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

                // Load recents
                Console.WriteLine("Loading recents...");
                await LoadRecents();
                Console.WriteLine($"Recents loaded. Count: {VisitItems.Count}");

                // Load favorites
                Console.WriteLine("Loading favorites...");
                await LoadFavorites();
                Console.WriteLine($"Favorites loaded. Count: {FavoriteCompanies.Count}");

                // Load trending deals
                Console.WriteLine("Loading trending deals...");
                await LoadTrendingDeals();
                Console.WriteLine($"Trending deals loaded. Count: {TrendingDeals.Count}");

                // Load recent activities
                Console.WriteLine("Loading recent activities...");
                await LoadRecentActivities();
                Console.WriteLine($"Recent activities loaded. Count: {RecentActivities.Count}");

                // Load user stats
                await LoadUserStats();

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

        // New methods for the enhanced features

        private async Task LoadTrendingDeals()
        {
            try
            {
                // In a real implementation, this would fetch from your database
                // For now, adding demo data
                TrendingDeals.Clear();

                TrendingDeals.Add(new TrendingDeal
                {
                    DealId = 1,
                    CompanyId = 101,
                    Title = "50% Off First Visit",
                    Description = "Get 50% off your first visit to Coastal Cafe. Limited time offer!",
                    UsageCount = 127,
                    TimeLeft = "3 days left"
                });

                TrendingDeals.Add(new TrendingDeal
                {
                    DealId = 2,
                    CompanyId = 102,
                    Title = "Buy One Get One Free",
                    Description = "Buy one meal and get the second one free at Urban Bistro.",
                    UsageCount = 89,
                    TimeLeft = "1 week left"
                });

                TrendingDeals.Add(new TrendingDeal
                {
                    DealId = 3,
                    CompanyId = 103,
                    Title = "Free Appetizer",
                    Description = "Get a free appetizer with any entree purchase at Seaside Grill.",
                    UsageCount = 215,
                    TimeLeft = "5 days left"
                });

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    lblNoTrendingDeals.IsVisible = TrendingDeals.Count == 0;
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading trending deals: {ex.Message}");
            }
        }

        private async Task LoadRecentActivities()
        {
            try
            {
                // In a real implementation, this would fetch from your database
                // For now, adding demo data
                RecentActivities.Clear();

                RecentActivities.Add(new ActivityItem
                {
                    ActivityId = 1,
                    ActivityType = ActivityType.ReferralSent,
                    ActivityIcon = "send_icon.png",
                    IconBackground = "#E1F5FE",
                    ActivityDescription = "You sent a referral",
                    CompanyName = "Coastal Cafe",
                    TimeAgo = "2 hours ago"
                });

                RecentActivities.Add(new ActivityItem
                {
                    ActivityId = 2,
                    ActivityType = ActivityType.DealRedeemed,
                    ActivityIcon = "check_icon.png",
                    IconBackground = "#E8F5E9",
                    ActivityDescription = "Your referral was redeemed",
                    CompanyName = "Urban Bistro",
                    TimeAgo = "Yesterday"
                });

                RecentActivities.Add(new ActivityItem
                {
                    ActivityId = 3,
                    ActivityType = ActivityType.EarningReceived,
                    ActivityIcon = "moneyy_icon.png",
                    IconBackground = "#FFF8E1",
                    ActivityDescription = "You earned $3.00",
                    CompanyName = "Seaside Grill",
                    TimeAgo = "2 days ago"
                });

                RecentActivities.Add(new ActivityItem
                {
                    ActivityId = 4,
                    ActivityType = ActivityType.NewFavorite,
                    ActivityIcon = "star_icon.png",
                    IconBackground = "#FFF3E0",
                    ActivityDescription = "You favorited",
                    CompanyName = "Mountain View Cafe",
                    TimeAgo = "3 days ago"
                });

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    lblNoActivity.IsVisible = RecentActivities.Count == 0;
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading recent activities: {ex.Message}");
            }
        }

        private async Task LoadUserStats()
        {
            try
            {
                // In a real implementation, this would fetch from your database
                // For now, setting demo data
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    lblActiveDealsCount.Text = "8";
                    lblSentCount.Text = "47";
                    lblEarnedAmount.Text = "$72";
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading user stats: {ex.Message}");
            }
        }

        // Event handlers for new UI elements

        private async void OnTrendingDealTapped(object sender, EventArgs e)
        {
            var frame = sender as Frame;
            if (frame?.BindingContext is TrendingDeal deal)
            {
                try
                {
                    await DisplayAlert("Trending Deal", $"You selected: {deal.Title}", "OK");

                    // In a real implementation, you'd navigate to the company details
                    // await Shell.Current.GoToAsync($"{RouteManager.CompanyDetails}?companyId={deal.CompanyId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error handling trending deal tap: {ex.Message}");
                    await DisplayAlert("Error", "Unable to view deal details.", "OK");
                }
            }
        }

        private async void OnViewAllActivityTapped(object sender, EventArgs e)
        {
            await DisplayAlert("View All Activity", "This will show all your recent activity.", "OK");

            // In a real implementation, you'd navigate to an activity history page
            // await Shell.Current.GoToAsync(RouteManager.ActivityHistory);
        }

        private async void OnFindNewDealsTapped(object sender, EventArgs e)
        {
            await DisplayAlert("Find New Deals", "This will help you discover new deals to share.", "OK");

            // In a real implementation, you'd navigate to a deal discovery page
            // await Shell.Current.GoToAsync(RouteManager.DealDiscovery);
        }

        private async Task PopulateUserCard()
        {
            string email = Preferences.Get("UserEmail", string.Empty);
            await PopulateUserSessionAsync(email);
            // Set the label texts
            lblUserName.Text = UserSession.Instance.FullName;
            lblUserTitle.Text = $"Level: {GetLevel(UserSession.Instance.Level)}";
            lblLevel.Text = $"{GetLevel(UserSession.Instance.Level)}";

            try
            {
                var profilePictureSource = await GetProfilePictureAsync(email);
                imgProfile.Source = profilePictureSource;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load profile picture: {ex.Message}");
            }
            //// Set the profile picture
            //imgProfile.Source = "profile_icon.jpg";
            // Get location
            var location = await _locationService.GetLocationAsync();
            lblAdditionalInfo2.Text = $"Location: {location}";
        }
        private async void OnLevelsClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(RouteManager.AmbassadorLevels);
        }
        private async void OnCardTapped(object sender, EventArgs e)
        {
            var frame = sender as Frame;
            if (frame?.BindingContext is Company company)
            {
                try
                {
                    // Show loading indicator
                    IsBusy = true;

                    // Pre-fetch company details before navigation
                    var companyDetails = await _companyService.GetCompanyDetailsAsync(company.UserId);

                    // Cache the result
                    CompanyCache.SetCompanyDetails(company.UserId, companyDetails);

                    // Navigate to the details page
                    await Shell.Current.GoToAsync($"{RouteManager.CompanyDetails}?companyId={company.UserId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error navigating to details page: {ex.Message}");
                    await DisplayAlert("Error", "Unable to open company details.", "OK");
                }
                finally
                {
                    IsBusy = false;
                }
            }
        }
        private async void OnClaimDealTapped(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(RouteManager.RedeemCode);
        }
        private async Task LoadFavorites()
        {
            try
            {
                var newFavorites = await _companyService.GetUserFavoritesAsync(UserSession.Instance.UserID);
                Console.WriteLine($"Loaded {newFavorites.Count} favorites from database");

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    // Remove items that are no longer favorites
                    for (int i = FavoriteCompanies.Count - 1; i >= 0; i--)
                    {
                        var existingCompany = FavoriteCompanies[i];
                        if (!newFavorites.Any(c => c.UserId == existingCompany.UserId))
                        {
                            FavoriteCompanies.RemoveAt(i);
                        }
                    }

                    // Add new favorites and update existing ones
                    foreach (var newCompany in newFavorites)
                    {
                        var existingCompany = FavoriteCompanies.FirstOrDefault(c => c.UserId == newCompany.UserId);
                        if (existingCompany == null)
                        {
                            FavoriteCompanies.Add(newCompany);
                            Console.WriteLine($"Added favorite: {newCompany.Title}");
                        }
                    }

                    // Update the visibility of the no items label
                    lblNoItemsFavorite.IsVisible = FavoriteCompanies.Count == 0;
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading favorites: {ex.Message}");
            }
        }
        private async Task LoadRecents()
        {
            try
            {
                var recents = await _companyService.GetUserRecentsAsync(UserSession.Instance.UserID);
                Console.WriteLine($"Loaded {recents.Count} recents from database");

                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    // Remove items that are no longer in recents
                    for (int i = VisitItems.Count - 1; i >= 0; i--)
                    {
                        var existingCompany = VisitItems[i];
                        if (!recents.Any(c => c.UserId == existingCompany.UserId))
                        {
                            VisitItems.RemoveAt(i);
                        }
                    }

                    // Add new items and update existing ones
                    foreach (var newCompany in recents)
                    {
                        var existingCompany = VisitItems.FirstOrDefault(c => c.UserId == newCompany.UserId);
                        if (existingCompany == null)
                        {
                            VisitItems.Add(newCompany);
                            Console.WriteLine($"Added recents: {newCompany.Title}");
                        }
                    }

                    // Update the visibility of the no items label
                    lblNoItems.IsVisible = recents.Count == 0;
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading recents: {ex.Message}");
            }
        }

        private async void OnStarTapped(object sender, EventArgs e)
        {
            if (sender is ImageButton imageButton && imageButton.BindingContext is Company company)
            {
                try
                {
                    // Disable the button while processing to prevent multiple clicks
                    imageButton.IsEnabled = false;

                    // Since this is in the favorites section, we know it's already a favorite
                    // Just remove it from favorites
                    await _companyService.RemoveFavoriteAsync(UserSession.Instance.UserID, company.UserId);

                    // Remove from the UI collection
                    var itemToRemove = FavoriteCompanies.FirstOrDefault(c => c.UserId == company.UserId);
                    if (itemToRemove != null)
                    {
                        await MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            FavoriteCompanies.Remove(itemToRemove);
                            // Update the no items label visibility after removing the item
                            lblNoItemsFavorite.IsVisible = FavoriteCompanies.Count == 0;
                        });
                    }

                    // Notify other pages that favorites have changed
                    MessagingCenter.Send(this, "FavoritesChanged", company.UserId);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error updating favorite: {ex.Message}");
                    await DisplayAlert("Error", "Unable to update favorite status", "OK");
                }
                finally
                {
                    // Re-enable the button
                    imageButton.IsEnabled = true;
                }
            }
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
                // Execute the query to fetch the profile picture
                var result = await SQLHelper.ExecuteQueryAsync(query, parameters);

                if (result.Count > 0 && result[0].TryGetValue("ProfilePicture", out object? profilePictureData) && profilePictureData != DBNull.Value)
                {
                    // Convert the varbinary data to a byte array
                    byte[] binaryData = (byte[])profilePictureData;

                    // Convert the byte array to an ImageSource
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
                // Log the exception or handle it as needed
                Console.WriteLine($"Error fetching profile picture: {ex.Message}");
                throw;
            }
        }

    }
    public class VisitItem : INotifyPropertyChanged
    {
        public string VisitImage { get; set; }
        public string VisitTitle { get; set; }

        private bool _isFavorite;
        public bool IsFavorite
        {
            get => _isFavorite;
            set
            {
                if (_isFavorite != value)
                {
                    _isFavorite = value;
                    OnPropertyChanged(nameof(IsFavorite));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public class TrendingDeal
    {
        public int DealId { get; set; }
        public int CompanyId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int UsageCount { get; set; }
        public string TimeLeft { get; set; }
    }

    public enum ActivityType
    {
        ReferralSent,
        DealRedeemed,
        EarningReceived,
        NewFavorite
    }

    public class ActivityItem
    {
        public int ActivityId { get; set; }
        public ActivityType ActivityType { get; set; }
        public string ActivityIcon { get; set; }
        public string IconBackground { get; set; }
        public string ActivityDescription { get; set; }
        public string CompanyName { get; set; }
        public string TimeAgo { get; set; }
    }

}
