using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Xml.Linq;

namespace ReferralApp115;

public partial class CompanyBrowser : ContentPage
{
    public ObservableCollection<CatalogItem> CatalogItems { get; set; }
    private readonly LocationService _locationService;

    public CompanyBrowser()
    {
        InitializeComponent();
        CatalogItems = new ObservableCollection<CatalogItem>();
        catalogCollectionView.ItemsSource = CatalogItems;
        _locationService = new LocationService(Geolocation.Default, Geocoding.Default);

        LoadInitialLocation(_locationService);

        // Start loading data immediately
        LoadInitialDataAsync();
    }

    private async void LoadInitialLocation(LocationService _locationService)
    {
        var location = await _locationService.GetLocationAsync();
        await MainThread.InvokeOnMainThreadAsync(() =>
        {
            CurrentLocationLabel.Text = location?.ToString() ?? "Location unavailable";
        });
    }

    private async void LoadInitialDataAsync()
    {
        try
        {
            // Load basic catalog data first
            await LoadBasicCatalogDataAsync();

            // Then load location and images sequentially
            await LoadLocationAndImagesSequentiallyAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading initial data: {ex.Message}");
        }
    }

    private async Task LoadBasicCatalogDataAsync()
    {
        // Modified query to include UserID for joining with Deals table
        string usersQuery = "SELECT TOP 25 UserID, FullName, Description FROM Users WHERE UserType = 'Referrant'";
        var usersResult = await SQLHelper.ExecuteQueryAsync(usersQuery);

        foreach (var userRow in usersResult)
        {
            // Get the UserID to match with CompanyID in Deals
            int userId = Convert.ToInt32(userRow["UserID"]);

            // Query the Deals table for this company
            string dealsQuery = "SELECT DealID, DealDescription, ReferrerPayment, ReferreeDeal, ExpirationDate FROM Deals WHERE CompanyID = @CompanyID";
            var parameters = new Dictionary<string, object>
        {
            { "@CompanyID", userId }
        };
            var dealsResult = await SQLHelper.ExecuteQueryAsync(dealsQuery, parameters);

            // Create ReferralDeals collection
            var referralDeals = new ObservableCollection<ReferenceItem>();

            // Populate deals for this company
            foreach (var dealRow in dealsResult)
            {
                var referenceItem = new ReferenceItem
                {
                    Title = dealRow["DealDescription"]?.ToString() ?? string.Empty,
                    Subtitle = $"${dealRow["ReferrerPayment"]?.ToString() ?? "0"} payment",
                    DollarAmount = $"{dealRow["ReferreeDeal"]?.ToString() ?? "0"}",
                    ExpirationDate = dealRow["ExpirationDate"] != DBNull.Value
                        ? $"Expires {((DateTime)dealRow["ExpirationDate"]).ToString("MMM dd, yyyy")}"
                        : "No expiration date"
                };
                referralDeals.Add(referenceItem);
            }

            // If no deals were found, add a default deal (optional - remove if not needed)
            if (referralDeals.Count == 0)
            {
                referralDeals.Add(new ReferenceItem
                {
                    Title = "Default Offer",
                    Subtitle = "$2.00 payment",
                    DollarAmount = "$5.00 off",
                    ExpirationDate = "Expires after 30 days"
                });
            }

            var catalogItem = new CatalogItem
            {
                Title = userRow["FullName"]?.ToString() ?? string.Empty,
                Description = userRow["Description"]?.ToString() ?? string.Empty,
                Miles = "Loading...",
                Hours = "8am-10pm",
                IsOpen = true,
                ImageSource = "default_placeholder_image",
                ReferralDeals = referralDeals
            };

            CatalogItems.Add(catalogItem);
        }
    }

    private async Task LoadLocationAndImagesSequentiallyAsync()
    {
        try
        {
            // Load profile pictures first
            await LoadProfilePicturesAsync();

            // Then load all location data 
            await LoadLocationDataAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading location and images: {ex.Message}");
        }
    }

    // Only showing the changed method - the rest of the code remains exactly the same
    private async Task LoadProfilePicturesAsync()
    {
        string query = "SELECT FullName, ProfilePicture FROM Users WHERE UserType = 'Referrant'";
        var queryResult = await SQLHelper.ExecuteQueryAsync(query);

        foreach (var row in queryResult)
        {
            var title = row["FullName"]?.ToString();
            var catalogItem = CatalogItems.FirstOrDefault(item => item.Title == title);

            if (catalogItem != null && row.TryGetValue("ProfilePicture", out object? profilePictureData) && profilePictureData != DBNull.Value)
            {
                try
                {
                    byte[] binaryData = (byte[])profilePictureData;
                    await MainThread.InvokeOnMainThreadAsync(() =>
                    {
                        // Create a memory stream that we can dispose of after use
                        using var stream = new MemoryStream(binaryData);
                        var imageSource = ImageSource.FromStream(() => new MemoryStream(binaryData));
                        catalogItem.ImageSource = imageSource;
                        catalogItem.NotifyPropertyChanged(nameof(CatalogItem.ImageSource));
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading profile picture for {title}: {ex.Message}");
                }
            }
        }
    }

    private async Task LoadLocationDataAsync()
    {
        try
        {
            // Get current location once
            var location = await _locationService.GetCurrentLocationCoordinatesAsync();
            if (location == null)
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    CurrentLocationLabel.Text = "Location unavailable";
                });
                return;
            }

            // Fetch addresses in one query
            string query = "SELECT FullName, Address FROM Users WHERE UserType = 'Referrant'";
            var queryResult = await SQLHelper.ExecuteQueryAsync(query);

            // Prepare tasks for distance calculations
            var tasks = new List<Task>();

            foreach (var row in queryResult)
            {
                tasks.Add(Task.Run(async () =>
                {
                    var title = row["FullName"]?.ToString();
                    var catalogItem = CatalogItems.FirstOrDefault(item => item.Title == title);
                    var address = row["Address"]?.ToString();

                    if (catalogItem != null && !string.IsNullOrEmpty(address))
                    {
                        try
                        {
                            double distance = await _locationService.GetDistanceToAddressInMilesAsync(address);

                            // Update the catalog item
                            await MainThread.InvokeOnMainThreadAsync(() =>
                            {
                                catalogItem.Miles = $"{distance:F1} miles away";
                                catalogItem.NotifyPropertyChanged(nameof(CatalogItem.Miles));
                            });
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error calculating distance for {title}: {ex.Message}");
                            await MainThread.InvokeOnMainThreadAsync(() =>
                            {
                                catalogItem.Miles = "Distance unavailable";
                                catalogItem.NotifyPropertyChanged(nameof(CatalogItem.Miles));
                            });
                        }
                    }
                }));
            }

            // Run tasks with a limited degree of parallelism
            const int maxConcurrency = 5; // Adjust this based on device capabilities
            await RunTasksWithConcurrencyLimit(tasks, maxConcurrency);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading location data: {ex.Message}");
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                CurrentLocationLabel.Text = "Location unavailable";
            });
        }
    }

    private async Task RunTasksWithConcurrencyLimit(List<Task> tasks, int maxConcurrency)
    {
        var throttler = new SemaphoreSlim(maxConcurrency);
        var taskList = new List<Task>();

        foreach (var task in tasks)
        {
            await throttler.WaitAsync();
            taskList.Add(task.ContinueWith(t => throttler.Release()));
        }

        await Task.WhenAll(taskList);
    }


    // Event handlers remain the same
    private async void OnItemClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var selectedItem = button?.BindingContext as CatalogItem;

        if (selectedItem != null)
        {
            var dto = await CatalogItemDto.FromCatalogItem(selectedItem);
            var selectedItemJson = System.Text.Json.JsonSerializer.Serialize(dto);
            await Shell.Current.GoToAsync($"CompanyDetailsPage?selectedItem={Uri.EscapeDataString(selectedItemJson)}");
        }
    }

    private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
    }

    private void OnChangeLocationClicked(object sender, EventArgs e)
    {
    }
}

// CatalogItem class remains the same
public class CatalogItem : INotifyPropertyChanged
{
    private string _title;
    private ImageSource _imageSource;  // Changed from string to ImageSource
    private string _description;
    private string _miles;
    private string _hours;
    private bool _isOpen;
    private ObservableCollection<ReferenceItem> _referralDeals;

    public event PropertyChangedEventHandler PropertyChanged;

    public string Title
    {
        get => _title;
        set
        {
            _title = value;
            NotifyPropertyChanged();
        }
    }

    public ImageSource ImageSource  // Changed from string to ImageSource
    {
        get => _imageSource;
        set
        {
            _imageSource = value;
            NotifyPropertyChanged();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            NotifyPropertyChanged();
        }
    }

    public string Miles
    {
        get => _miles;
        set
        {
            _miles = value;
            NotifyPropertyChanged();
        }
    }

    public string Hours
    {
        get => _hours;
        set
        {
            _hours = value;
            NotifyPropertyChanged();
        }
    }

    public bool IsOpen
    {
        get => _isOpen;
        set
        {
            _isOpen = value;
            NotifyPropertyChanged();
        }
    }

    public ObservableCollection<ReferenceItem> ReferralDeals
    {
        get => _referralDeals;
        set
        {
            _referralDeals = value;
            NotifyPropertyChanged();
        }
    }

    public void NotifyPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
public class OpenClosedConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isOpen)
        {
            return isOpen ? "Open" : "Closed";
        }
        return "Closed"; // Default
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

public class BooleanToColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is bool isOpen)
        {
            return isOpen ? Colors.Green : Colors.Red;
        }
        return Colors.Red; // Default
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
// Add this new DTO class
public class CatalogItemDto
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Miles { get; set; }
    public string Hours { get; set; }
    public bool IsOpen { get; set; }
    public ObservableCollection<ReferenceItem> ReferralDeals { get; set; }
    public string ImageData { get; set; } // Store image as base64 string

    // Constructor to create DTO from CatalogItem
    public static async Task<CatalogItemDto> FromCatalogItem(CatalogItem item)
    {
        string imageData = null;
        if (item.ImageSource is StreamImageSource streamImageSource)
        {
            try
            {
                using var stream = await streamImageSource.Stream(CancellationToken.None);
                if (stream != null)
                {
                    using var memoryStream = new MemoryStream();
                    await stream.CopyToAsync(memoryStream);
                    imageData = Convert.ToBase64String(memoryStream.ToArray());
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting image to base64: {ex.Message}");
            }
        }

        return new CatalogItemDto
        {
            Title = item.Title,
            Description = item.Description,
            Miles = item.Miles,
            Hours = item.Hours,
            IsOpen = item.IsOpen,
            ReferralDeals = item.ReferralDeals,
            ImageData = imageData
        };
    }

    // Method to convert back to CatalogItem
    public CatalogItem ToCatalogItem()
    {
        var catalogItem = new CatalogItem
        {
            Title = Title,
            Description = Description,
            Miles = Miles,
            Hours = Hours,
            IsOpen = IsOpen,
            ReferralDeals = ReferralDeals
        };

        // Convert base64 string back to ImageSource
        if (!string.IsNullOrEmpty(ImageData))
        {
            try
            {
                byte[] imageBytes = Convert.FromBase64String(ImageData);
                catalogItem.ImageSource = ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error converting base64 to image: {ex.Message}");
                catalogItem.ImageSource = "default_placeholder_image";
            }
        }
        else
        {
            catalogItem.ImageSource = "default_placeholder_image";
        }

        return catalogItem;
    }
}