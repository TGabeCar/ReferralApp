using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Xml.Linq;

namespace ReferralApp111;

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
        string query = "SELECT TOP 25 FullName, Description FROM Users WHERE UserType = 'Referrant'";
        var queryResult = await SQLHelper.ExecuteQueryAsync(query);

        foreach (var row in queryResult)
        {
            var catalogItem = new CatalogItem
            {
                Title = row["FullName"]?.ToString() ?? string.Empty,
                Description = row["Description"]?.ToString() ?? string.Empty,
                Miles = "Loading...",
                Hours = "8am-10pm",
                IsOpen = true,
                ImageSource = "default_placeholder_image", // Set a placeholder image
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Generic Referral", Subtitle = "$2.50 payment", DollarAmount = "$4.50 off", ExpirationDate = "Expires after 15 days" },
                    new ReferenceItem { Title = "Generic Promo", Subtitle = "$3.75 payment", DollarAmount = "$6.00 off", ExpirationDate = "Expires after 7 days" }
                }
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
            var selectedItemJson = System.Text.Json.JsonSerializer.Serialize(selectedItem);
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
