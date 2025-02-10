using Microsoft.Maui;
using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel.Communication;
using System.ComponentModel;

namespace ReferralApp123
{
    public partial class MainPage : ContentPage
    {
        private readonly LocationService _locationService;
        private readonly CompanyService _companyService;

        public ObservableCollection<Company> VisitItems { get; private set; }
        public ObservableCollection<Company> FavoriteCompanies { get; private set; }

        private bool _isInitialized = false;


        public MainPage(LocationService locationService, CompanyService companyService)
        {
            InitializeComponent();
            _locationService = locationService;
            _companyService = companyService;

            // Initialize collections
            VisitItems = new ObservableCollection<Company>();
            FavoriteCompanies = new ObservableCollection<Company>();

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
                    LoadRecents()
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
        //private void PopulateAwards()
        //{
        //    Awards = new ObservableCollection<Award>
        //    {
        //        new Award { ImageSource = "award_icon.png", Description = "$500 Earned" },
        //        new Award { ImageSource = "award_icon.png", Description = "1000 Referrals!" },
        //        new Award { ImageSource = "award_icon.png", Description = "500 Referrals!" },
        //        new Award { ImageSource = "award_icon.png", Description = "Brand Ambassador" },
        //        new Award { ImageSource = "award_icon.png", Description = "Referral Master" },
        //        new Award { ImageSource = "award_icon.png", Description = "100 Referrals!" },
        //        new Award { ImageSource = "award_icon.png", Description = "10th Referral" },
        //        new Award { ImageSource = "award_icon.png", Description = "First Referral" }
        //    };
        //}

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
        private async void OnButtonClicked(object sender, EventArgs e)
        {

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
                    await Shell.Current.GoToAsync($"CompanyDetailsPage?companyId={company.UserId}");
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
            await Shell.Current.GoToAsync(nameof(RedeemCode));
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

    public class Award
    {
        public string ImageSource { get; set; }
        public string Description { get; set; }
    }

}
