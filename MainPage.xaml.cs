using Microsoft.Maui;
using System.Collections.ObjectModel;
using Microsoft.Maui.ApplicationModel.Communication;
using System.ComponentModel;

namespace ReferralApp111
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        public ObservableCollection<VisitItem> VisitItems { get; set; }
        public ObservableCollection<VisitItem> FavoriteItems { get; set; }
        public ObservableCollection<Award> Awards { get; set; }


        public MainPage()
        {
            InitializeComponent();

            PopulateUserCard();

            PopulateVisits();

            PopulateAwards();

            BindingContext = this;
        }

        private void PopulateVisits()
        {
            //lblNoItems.IsVisible = true;
            VisitItems = new ObservableCollection<VisitItem>
            {
                new VisitItem { VisitImage = "pizzabros.png", VisitTitle = "Pizza Bros" },
                new VisitItem { VisitImage = "calliope.png", VisitTitle = "Calliope" },
                new VisitItem { VisitImage = "circlek.png", VisitTitle = "Circle K" },
                new VisitItem { VisitImage = "tire.png", VisitTitle = "Tire Dealership" },
                new VisitItem { VisitImage = "helicopter.png", VisitTitle = "Helicopter Tour" },
                new VisitItem { VisitImage = "realestate.png", VisitTitle = "Real Estate Co" },
                new VisitItem { VisitImage = "autodealership.png", VisitTitle = "Auto Dealership" }
            };

            //lblNoItemsFavorites.IsVisible = true;
            FavoriteItems = new ObservableCollection<VisitItem>
            {
                new VisitItem { VisitImage = "helicopter.png", VisitTitle = "Helicopter Tour" },
                new VisitItem { VisitImage = "realestate.png", VisitTitle = "Real Estate Co" },
                new VisitItem { VisitImage = "autodealership.png", VisitTitle = "Auto Dealership" },
                new VisitItem { VisitImage = "pizzabros.png", VisitTitle = "Pizza Bros" },
                new VisitItem { VisitImage = "calliope.png", VisitTitle = "Calliope" },
                new VisitItem { VisitImage = "circlek.png", VisitTitle = "Circle K" },
                new VisitItem { VisitImage = "tire.png", VisitTitle = "Tire Dealership" }
            };
        }
        private void PopulateAwards()
        {
            Awards = new ObservableCollection<Award>
            {
                new Award { ImageSource = "award_icon.png", Description = "$500 Earned" },
                new Award { ImageSource = "award_icon.png", Description = "1000 Referrals!" },
                new Award { ImageSource = "award_icon.png", Description = "500 Referrals!" },
                new Award { ImageSource = "award_icon.png", Description = "Brand Ambassador" },
                new Award { ImageSource = "award_icon.png", Description = "Referral Master" },
                new Award { ImageSource = "award_icon.png", Description = "100 Referrals!" },
                new Award { ImageSource = "award_icon.png", Description = "10th Referral" },
                new Award { ImageSource = "award_icon.png", Description = "First Referral" }
            };
        }

        private async void PopulateUserCard()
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
            var locationService = new LocationService(Geolocation.Default, Geocoding.Default);
            var location = await locationService.GetLocationAsync();
            lblAdditionalInfo2.Text = $"Location: {location}";
        }
        private async void OnButtonClicked(object sender, EventArgs e)
        {

        }
        private void OnStarTapped(object sender, EventArgs e)
        {
            if (sender is ImageButton imageButton)
            {
                if (imageButton.Source.ToString().Contains("stardark_icon.png"))
                {
                    imageButton.Source = "star_icon.png";
                }
                else
                {
                    imageButton.Source = "stardark_icon.png";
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
                    // No user found with the specified email
                    return false;
                }

                var userData = result[0]; // Assuming email is unique and we only get one row

                // Populate the UserSession singleton instance
                var userSession = UserSession.Instance;

                userSession.UserID = Convert.ToInt32(userData["UserID"]);
                userSession.Email = userData["Email"].ToString();
                userSession.PhoneNumber = userData["PhoneNumber"]?.ToString();
                userSession.FullName = userData["FullName"]?.ToString();
                userSession.UserType = userData["UserType"].ToString();
                userSession.ProfilePicture = userData["ProfilePicture"] as byte[];
                userSession.Level = Convert.ToInt32(userData["Level"]);
                userSession.JoinDate = Convert.ToDateTime(userData["JoinDate"]);
                userSession.Address = userData["Address"]?.ToString();
                userSession.HoursOfOperation = userData["HoursOfOperation"]?.ToString();
                userSession.Description = userData["Description"]?.ToString();
                userSession.AdditionalInfo = userData["AdditionalInfo"]?.ToString();
                userSession.LastLoginDate = userData["LastLoginDate"] as DateTime?;
                userSession.IsActive = Convert.ToBoolean(userData["IsActive"]);
                userSession.EmailChangeDate = userData["EmailChangeDate"] as DateTime?;
                userSession.PhoneNumberChangeDate = userData["PhoneNumberChangeDate"] as DateTime?;
                userSession.CreatedAt = Convert.ToDateTime(userData["CreatedAt"]);
                userSession.UpdatedAt = Convert.ToDateTime(userData["UpdatedAt"]);

                return true; // User session successfully populated
            }
            catch (Exception ex)
            {
                // Log the exception (you can replace this with your logging mechanism)
                Console.WriteLine($"Error populating UserSession: {ex.Message}");
                return false;
            }
        }
        public static string GetLevel(int level)
        {
            return level switch
            {
                0 => "Crawling",
                1 => "Walking",
                2 => "Jogging",
                3 => "Running",
                4 => "Sprinting",
                5 => "Flying",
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
