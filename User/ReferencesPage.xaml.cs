using System.Collections.ObjectModel;

namespace ReferralApp129;

public partial class ReferencesPage : ContentPage
{
    public ObservableCollection<ReferenceItem> Section1Items { get; set; }
    public ObservableCollection<ReferenceItem> Section2Items { get; set; }

    private bool _isInitialized = false;

    public const string ReloadSection1Message = "ReloadSection1";
    public const string ReloadSection2Message = "ReloadSection2";

    public ReferencesPage()
    {
        InitializeComponent();

        // Initialize empty collections
        Section1Items = new ObservableCollection<ReferenceItem>();
        Section2Items = new ObservableCollection<ReferenceItem>();

        // Load data from database
        LoadAllReferralDataAsync();

        // Bind the collections to the CollectionViews
        section1CollectionView.ItemsSource = Section1Items;
        section2CollectionView.ItemsSource = Section2Items;

        // Subscribe with specific types like MainPage does
        MessagingCenter.Subscribe<RedeemCode>(this, ReloadSection1Message, async (sender) =>
        {
            Console.WriteLine("ReferencesPage received ReloadSection1 message");
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await ReloadSection1();
            });
        });
        MessagingCenter.Subscribe<CompanyDetails>(this, ReloadSection2Message, async (sender) =>
        {
            Console.WriteLine("ReferencesPage received ReloadSection2 message");
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await ReloadSection2();
            });
        });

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
            // Update both sections when returning to the page
            await Task.WhenAll(
                ReloadSection1(),
                ReloadSection2()
            );
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<RedeemCode>(this, ReloadSection1Message);
        MessagingCenter.Unsubscribe<CompanyDetails>(this, ReloadSection2Message);
    }

    private async Task LoadAllReferralDataAsync()
    {
        try
        {
            // Show loading overlay and hide main content
            LoadingOverlay.IsVisible = true;
            MainContent.IsVisible = false;

            await Task.WhenAll(
                LoadReceivedReferralsAsync(),  // Section1Items
                LoadReferralDataAsync()        // Section2Items
            );
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Unable to load referral data.", "OK");
            Console.WriteLine($"Error loading all referral data: {ex}");
        }
        finally
        {
            // Hide loading overlay and show main content
            LoadingOverlay.IsVisible = false;
            MainContent.IsVisible = true;
        }
    }

    private async Task LoadReceivedReferralsAsync()
    {
        try
        {
            // In LoadReceivedReferralsAsync method, update the SELECT part:
            const string sql = @"
                SELECT 
                    business.FullName AS BusinessName,
                    referrer.FullName AS ReferrerName,
                    d.ReferreeDeal,
                    d.ExpirationDate,
                    cu.Status,
                    cu.UniqueCode
                FROM CouponUsage cu
                INNER JOIN Deals d ON cu.DealID = d.DealID
                INNER JOIN Users business ON cu.ReferrantID = business.UserID
                INNER JOIN Users referrer ON cu.ReferrerID = referrer.UserID
                WHERE cu.ReferreeID = @ReferreeID
                AND cu.IsActive = 1
                ORDER BY d.ExpirationDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@ReferreeID", UserSession.Instance.UserID }
            };

            var results = await SQLHelper.ExecuteQueryAsync(sql, parameters);

            Section1Items.Clear();
            foreach (var row in results)
            {
                var expirationDate = row["ExpirationDate"] as DateTime?;
                var formattedDate = expirationDate?.ToString("MM/dd/yy") ?? "No expiration";

                Section1Items.Add(new ReferenceItem
                {
                    Title = row["BusinessName"].ToString(),
                    Subtitle = row["ReferrerName"].ToString(),
                    DollarAmount = row["ReferreeDeal"].ToString(),
                    ExpirationDate = $"Expires: {formattedDate}",
                    Status = "Status: " + row["Status"].ToString(),
                    UniqueCode = row["UniqueCode"].ToString()
                });
            }

            // Update the "no items" label visibility
            NoItemsSection1Label.IsVisible = Section1Items.Count == 0;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Unable to load received referral data.", "OK");
            Console.WriteLine($"Error loading received referral data: {ex}");
        }
    }

    private async Task LoadReferralDataAsync()
    {
        try
        {
            const string sql = @"
                SELECT 
                    u.FullName AS BusinessName,
                    d.ReferreeDeal,
                    d.ReferrerPayment,
                    d.ExpirationDate,
                    cu.Status,
                    cu.UniqueCode
                FROM CouponUsage cu
                INNER JOIN Deals d ON cu.DealID = d.DealID
                INNER JOIN Users u ON cu.ReferrantID = u.UserID
                WHERE cu.ReferrerID = @ReferrerID
                AND cu.IsActive = 1
                ORDER BY d.ExpirationDate DESC";

            var parameters = new Dictionary<string, object>
            {
                { "@ReferrerID", UserSession.Instance.UserID }
            };

            var results = await SQLHelper.ExecuteQueryAsync(sql, parameters);

            Section2Items.Clear();
            foreach (var row in results)
            {
                var expirationDate = row["ExpirationDate"] as DateTime?;
                var formattedDate = expirationDate?.ToString("MM/dd/yy") ?? "No expiration";

                var payment = Convert.ToDecimal(row["ReferrerPayment"]);
                var formattedPayment = $"+${payment:F2}";

                Section2Items.Add(new ReferenceItem
                {
                    Title = row["BusinessName"].ToString(),
                    Subtitle = row["ReferreeDeal"].ToString(),
                    DollarAmount = formattedPayment,
                    ExpirationDate = $"Expires: {formattedDate}",
                    Status = "Status: " + row["Status"].ToString(),
                    UniqueCode = row["UniqueCode"].ToString()
                });
            }

            // Update the "no items" label visibility
            NoItemsSection2Label.IsVisible = Section2Items.Count == 0;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Unable to load referral data.", "OK");
            Console.WriteLine($"Error loading referral data: {ex}");
        }
    }

    // Your existing event handlers remain the same
    private async void OnButtonClicked(object sender, EventArgs e)
    {
        var button = sender as ImageButton;
        var item = button?.BindingContext as ReferenceItem;
        if (item != null)
        {
            await DisplayAlert("Item Details", $"Title: {item.Title}\nSubtitle: {item.Subtitle}", "OK");
        }
    }

    private async void OnFrameTapped(object sender, EventArgs e)
    {
        var frame = sender as Frame;
        var item = frame?.BindingContext as ReferenceItem;
        if (item != null)
        {
            var referralCodePage = new ReferralCode(
                item.Title,
                item.Subtitle,
                item.DollarAmount,
                item.ExpirationDate,
                item.UniqueCode,
                item.Status
            );
            await Navigation.PushAsync(referralCodePage);
        }
    }

    private async void OnNewReferralClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"//{RouteManager.Explore}");
    }
    private async void OnRedeemCodeClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(RouteManager.RedeemCode);
    }
    private void OnButtonPressed(object sender, EventArgs e)
    {
        var button = (Button)sender;
        button.BackgroundColor = Color.FromArgb("#b0a2e0");
    }

    private void OnButtonReleased(object sender, EventArgs e)
    {
        var button = (Button)sender;
        button.BackgroundColor = Colors.White;
    }
    // Add these methods to your ReferencesPage class
    public async Task ReloadSection1()
    {
        try
        {
            await LoadReceivedReferralsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Unable to reload received referrals.", "OK");
            Console.WriteLine($"Error reloading section 1: {ex}");
        }
    }

    public async Task ReloadSection2()
    {
        try
        {
            await LoadReferralDataAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Unable to reload referrals.", "OK");
            Console.WriteLine($"Error reloading section 2: {ex}");
        }
    }
}
public class ReferenceItem
{
    public string Title { get; set; }
    public string Subtitle { get; set; }
    public string DollarAmount { get; set; }
    public string ExpirationDate { get; set; }
    public string Status { get; set; }
    public string UniqueCode { get; set; }  // Added UniqueCode property
}
