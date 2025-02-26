//using Microsoft.UI.Xaml.Controls.Primitives;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.Text.Json;
namespace ReferralApp128;
[QueryProperty(nameof(CompanyId), "companyId")]
[QueryProperty(nameof(InitialTitle), "title")]  // Add this to accept initial title
public partial class CompanyDetails : ContentPage
{
    private readonly CompanyService _companyService;
    private int _companyId;
    private Company _company;
    private readonly string[] DaysOfWeek = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
    private bool _isFavorite;

    public string InitialTitle
    {
        get => _company?.Title;
        set
        {
            if (_company == null)
            {
                _company = new Company { Title = value };
                BindingContext = _company;
            }
        }
    }

    public int CompanyId
    {
        get => _companyId;
        set
        {
            _companyId = value;
            LoadCompanyDetailsAsync();
        }
    }

    public CompanyDetails(CompanyService companyService)  // Changed from ICompanyService to CompanyService
    {
        InitializeComponent();
        _companyService = companyService;

        // Set initial placeholder state
        _company = new Company
        {
            Title = "Loading...",
            Description = "Loading...",
            Miles = "Calculating...",
            ImageSource = "default_placeholder_image",
            ReferralDeals = new ObservableCollection<ReferralDeal>()
        };
        BindingContext = _company;
    }

    private async Task LoadCompanyDetailsAsync()
    {
        try
        {
            // Load company details
            _company = await _companyService.GetCompanyDetailsAsync(CompanyId);

            // Check favorite status
            _isFavorite = await _companyService.IsFavoriteAsync(UserSession.Instance.UserID, CompanyId);

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                BindingContext = _company;
                section1CollectionView.ItemsSource = _company.ReferralDeals;
                UpdateHoursDisplay();

                // Update favorite button
                favoriteButton.Source = _isFavorite ? "star_icon.png" : "stardark_icon.png";
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading company details: {ex.Message}");
            await DisplayAlert("Error", "Unable to load company details", "OK");
        }
    }
    private async void OnStarTapped(object sender, EventArgs e)
    {
        try
        {
            // Disable the button while processing
            favoriteButton.IsEnabled = false;

            if (_isFavorite)
            {
                await _companyService.RemoveFavoriteAsync(UserSession.Instance.UserID, CompanyId);
                favoriteButton.Source = "stardark_icon.png";
            }
            else
            {
                await _companyService.AddFavoriteAsync(UserSession.Instance.UserID, CompanyId);
                favoriteButton.Source = "star_icon.png";
            }

            _isFavorite = !_isFavorite;

            // Notify the MainPage that favorites have changed
            MessagingCenter.Send(this, "FavoritesChanged", CompanyId);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating favorite: {ex.Message}");
            await DisplayAlert("Error", "Unable to update favorite status", "OK");
        }
        finally
        {
            favoriteButton.IsEnabled = true;
        }
    }

    private void UpdateHoursDisplay()
    {
        hoursStackLayout.Children.Clear();

        if (_company.HoursArray == null || _company.HoursArray.Length != 7 ||
            _company.HoursArray.All(h => string.IsNullOrEmpty(h) || h.Equals("N/A", StringComparison.OrdinalIgnoreCase)))
        {
            AddHourRow("Hours", "Not Available");
            return;
        }

        for (int i = 0; i < 7; i++)
        {
            string hours = string.IsNullOrEmpty(_company.HoursArray[i]) ? "Not Available" : _company.HoursArray[i];
            AddHourRow(DaysOfWeek[i], hours);
        }

        var statusLabel = new Label
        {
            Text = _company.IsOpen ? "Open" : "Closed",
            FontSize = 16,
            TextColor = _company.IsOpen ? Colors.Green : Colors.Red,
            FontAttributes = FontAttributes.Bold,
            HorizontalOptions = LayoutOptions.Center
        };
        hoursStackLayout.Children.Add(statusLabel);
    }

    private void AddHourRow(string day, string hours)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
                {
                    new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) },
                    new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) }
                },
            Padding = new Thickness(10, 5)
        };

        var dayLabel = new Label
        {
            Text = day,
            FontAttributes = FontAttributes.Bold,
            TextColor = Colors.Black,
            FontSize = 16
        };

        var hoursLabel = new Label
        {
            Text = hours,
            HorizontalOptions = LayoutOptions.Start,
            TextColor = Color.FromArgb("#666666"),
            FontSize = 16
        };

        grid.Add(dayLabel, 0);
        grid.Add(hoursLabel, 1);

        hoursStackLayout.Children.Add(grid);
    }

    private async void OnButtonClicked(object sender, EventArgs e)
    {
        var frame = sender as Frame;
        var deal = frame?.BindingContext as ReferralDeal;
        if (deal != null)
        {
            var generator = new CouponCodeGenerator();
            string code = await generator.GenerateAndCreateCouponAsync(
                referrerUserId: UserSession.Instance.UserID,
                businessUserId: _companyId,
                dealId: deal.DealID
            );
            // Create two separate messages - one for before app installation and one for after
            string preInstallMessage = $"Hi there! \r\n\r\n" +
                $"I have a great deal for you at {_company.Title}! " +
                $"You can get {deal.DollarAmount} just by using this referral.\r\n\r\n" +
                $"Here's how:\r\n" +
                $"1.) First, download our app: https://play.google.com/store/apps/details?id=com.DirectPaidReferral.android\r\n" +
                $"2.) After installing, return to this message and copy this code: {code}\r\n" +
                $"3.) Open the app and enter the code to get your discount!\r\n" +
                $"4.) Enjoy your discount before it {deal.ExpirationDate.ToLower()}!\r\n\r\n" +
                $"It's quick, easy, and a great way to save on your next visit to {_company.Title}. Give it a try!";
            await Share.RequestAsync(new ShareTextRequest
            {
                Text = preInstallMessage,
                Title = "Share Deal Details"
            });

            // After successful share, send message to reload section2
            MessagingCenter.Send<CompanyDetails>(this, ReferencesPage.ReloadSection2Message);
            MessagingCenter.Send<CompanyDetails>(this, "RecentsChanged");
        }
    }

    private void OnHoursButtonClicked(object sender, EventArgs e)
    {
        hoursStackLayout.IsVisible = !hoursStackLayout.IsVisible;
        hoursArrow.Text = hoursStackLayout.IsVisible ? "\u25B2" : "\u25BC";
    }

    private async void OnWebsiteButtonClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_company?.Website))
        {
            try
            {
                await Browser.OpenAsync(new Uri(_company.Website), BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening website: {ex.Message}");
                await DisplayAlert("Error", "Unable to open website", "OK");
            }
        }
        else
        {
            await DisplayAlert("Info", "Website not available", "OK");
        }
    }

    private async void OnReviewButtonClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_company?.ReviewLink))
        {
            try
            {
                await Browser.OpenAsync(new Uri(_company.ReviewLink), BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening review link: {ex.Message}");
                await DisplayAlert("Error", "Unable to open review page", "OK");
            }
        }
        else
        {
            await DisplayAlert("Info", "Review link not available", "OK");
        }
    }

    private async void OnCallButtonClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_company?.PhoneNumber))
        {
            try
            {
                string formattedNumber = _company.PhoneNumber.Replace(" ", "")
                    .Replace("-", "").Replace("(", "").Replace(")", "");

                if (DeviceInfo.Platform == DevicePlatform.iOS)
                {
                    await Browser.OpenAsync(new Uri($"tel://{formattedNumber}"), BrowserLaunchMode.SystemPreferred);
                }
                else if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    await Launcher.OpenAsync(new Uri($"tel:{formattedNumber}"));
                }
                else
                {
                    PhoneDialer.Open(formattedNumber);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error making phone call: {ex.Message}");
                await DisplayAlert("Error",
                    $"Unable to open phone dialer. Please try dialing the number manually: {_company.PhoneNumber}",
                    "OK");
            }
        }
        else
        {
            await DisplayAlert("Info", "Phone number not available", "OK");
        }
    }

    private async void OnMapButtonClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_company?.Address))
        {
            try
            {
                var encodedAddress = Uri.EscapeDataString(_company.Address);

                if (DeviceInfo.Platform == DevicePlatform.iOS)
                {
                    var url = $"maps://?q={encodedAddress}";
                    await Launcher.OpenAsync(new Uri(url));
                }
                else if (DeviceInfo.Platform == DevicePlatform.Android)
                {
                    var url = $"geo:0,0?q={encodedAddress}";
                    await Launcher.OpenAsync(new Uri(url));
                }
                else
                {
                    var url = $"https://maps.google.com/?q={encodedAddress}";
                    await Browser.OpenAsync(url, BrowserLaunchMode.SystemPreferred);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error opening maps: {ex.Message}");
                await DisplayAlert("Error",
                    $"Unable to open maps application. Please try entering the address manually: {_company.Address}",
                    "OK");
            }
        }
        else
        {
            await DisplayAlert("Info", "Address not available", "OK");
        }
    }

    private void OnCancelButtonClicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}