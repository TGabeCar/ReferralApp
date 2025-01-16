using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Xml.Linq;

namespace ReferralApp110;

public partial class CompanyBrowser : ContentPage
{
    public ObservableCollection<CatalogItem> CatalogItems { get; set; }

    public CompanyBrowser()
    {
        InitializeComponent();

        SetCurrentLocation(); // Set initial location


        CatalogItems = new ObservableCollection<CatalogItem>
            {
            new CatalogItem {
                Title = "Pizza Bros",
                ImageSource = "pizzabros.png",
                Description = "Pizza Bros is a popular Chattanooga pizzeria known for its delicious New York-style pizza and a variety of other menu items like sandwiches, salads, and wings.",
                Miles = "3.4 miles away",
                Hours = "8am-10pm",
                IsOpen = true,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Pizza Bros Referral", Subtitle = "$2.50 payment", DollarAmount = "$4.50 off", ExpirationDate = "Expires after 15 days" },
                    new ReferenceItem { Title = "Pizza Bros Promo", Subtitle = "$3.75 payment", DollarAmount = "$6.00 off", ExpirationDate = "Expires after 7 days" }
                }
            },
            new CatalogItem {
                Title = "Calliope",
                ImageSource = "calliope.png",
                Description = "Calliope is a modern Levantine restaurant in Chattanooga, Tennessee, known for its unique blend of Middle Eastern flavors and local ingredients. They offer a variety of small plates, seafood, and meat dishes, as well as creative cocktails and a curated wine list.",
                Miles = "1.2 miles away",
                Hours = "8am-10pm",
                IsOpen = false,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Calliope Dinner Deal", Subtitle = "$1.50 payment", DollarAmount = "$5.00 off", ExpirationDate = "Expires after 30 days" },
                    new ReferenceItem { Title = "Calliope Lunch Promo", Subtitle = "$4.25 payment", DollarAmount = "$7.00 off", ExpirationDate = "Expires after 15 days" }
                }
            },
            new CatalogItem {
                Title = "Circle K",
                ImageSource = "circlek.jpg",
                Description = "Circle K is a chain of convenience stores that offer a variety of products and services, including gasoline, groceries, snacks, drinks, and more.",
                Miles = "3.0 miles away",
                Hours = "8am-10pm",
                IsOpen = true,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Fuel Savings", Subtitle = "$3.00 payment", DollarAmount = "$5.50 off", ExpirationDate = "Expires after 7 days" },
                    new ReferenceItem { Title = "Snack Combo", Subtitle = "$2.00 payment", DollarAmount = "$3.50 off", ExpirationDate = "Expires after 15 days" }
                }
            },
            new CatalogItem {
                Title = "Chatt Helicopter Tours",
                ImageSource = "helicopter.jpg",
                Description = "This company offers a variety of tours, including a 15-minute introductory tour, a 30-minute scenic tour, and a 60-minute grand tour. They also offer private charters and special events packages.",
                Miles = "3.4 miles away",
                Hours = "8am-10pm",
                IsOpen = true,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Tour Discount", Subtitle = "$4.50 payment", DollarAmount = "$7.50 off", ExpirationDate = "Expires after 30 days" },
                    new ReferenceItem { Title = "Group Booking", Subtitle = "$2.75 payment", DollarAmount = "$5.00 off", ExpirationDate = "Expires after 15 days" }
                }
            },
            new CatalogItem {
                Title = "Real Estate Co",
                ImageSource = "realestate.jpg",
                Description = "A local real estate company committed to helping clients find their perfect home or investment property. Our experienced agents offer personalized service and in-depth market knowledge.",
                Miles = "0.3 miles away",
                Hours = "8am-10pm",
                IsOpen = true,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Buyer Referral", Subtitle = "$5.00 payment", DollarAmount = "$6.50 off", ExpirationDate = "Expires after 30 days" },
                    new ReferenceItem { Title = "Seller Connect", Subtitle = "$3.50 payment", DollarAmount = "$5.00 off", ExpirationDate = "Expires after 15 days" }
                }
            },
            new CatalogItem {
                Title = "Insurance Company",
                ImageSource = "insurance.jpg",
                Description = "Your trusted insurance partner, providing comprehensive coverage for your unique needs. With a focus on personalized service and competitive rates, we offer a wide range of insurance products.",
                Miles = "9.4 miles away",
                Hours = "8am-10pm",
                IsOpen = true,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Policy Referral", Subtitle = "$1.75 payment", DollarAmount = "$4.00 off", ExpirationDate = "Expires after 7 days" },
                    new ReferenceItem { Title = "New Client Bonus", Subtitle = "$4.00 payment", DollarAmount = "$6.50 off", ExpirationDate = "Expires after 15 days" }
                }
            },
            new CatalogItem {
                Title = "Auto Dealership",
                ImageSource = "autodealership.jpg",
                Description = "Your premier destination for new and used vehicles. Our knowledgeable sales team is dedicated to helping you find the perfect car, truck, or SUV to fit your lifestyle.",
                Miles = "1.5 miles away",
                Hours = "8am-10pm",
                IsOpen = false,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Referral Bonus", Subtitle = "$3.25 payment", DollarAmount = "$5.50 off", ExpirationDate = "Expires after 30 days" },
                    new ReferenceItem { Title = "Trade-In Special", Subtitle = "$2.00 payment", DollarAmount = "$4.00 off", ExpirationDate = "Expires after 15 days" }
                }
            },
            new CatalogItem {
                Title = "Tire Dealership",
                ImageSource = "tire.jpg",
                Description = "Your one-stop shop for tires and automotive services. We offer a wide selection of tires from top brands, expert installation, and routine maintenance to keep your vehicle running smoothly.",
                Miles = "3.4 miles away",
                Hours = "8am-10pm",
                IsOpen = true,
                ReferralDeals = new ObservableCollection<ReferenceItem> {
                    new ReferenceItem { Title = "Tire Referral", Subtitle = "$4.75 payment", DollarAmount = "$6.50 off", ExpirationDate = "Expires after 15 days" },
                    new ReferenceItem { Title = "Service Discount", Subtitle = "$1.50 payment", DollarAmount = "$3.50 off", ExpirationDate = "Expires after 7 days" }
                }
            },
            
                // Continue updating other companies similarly...
            };
        catalogCollectionView.ItemsSource = CatalogItems;
    }

    // Event handler for item click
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

    private async void SetCurrentLocation()
    {
        // Get location
        var locationService = new LocationService(Geolocation.Default, Geocoding.Default);
        var location = await locationService.GetLocationAsync();
        CurrentLocationLabel.Text = $"{location}";
    }


}

// Data model for catalog item
public class CatalogItem
{
    public string Title { get; set; }
    public string ImageSource { get; set; }
    public string Description { get; set; }
    public string Miles { get; set; }
    public string Hours { get; set; }
    public bool IsOpen { get; set; }
    public ObservableCollection<ReferenceItem> ReferralDeals { get; set; } = new ObservableCollection<ReferenceItem>();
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
