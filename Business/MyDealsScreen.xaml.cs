using System.Collections.ObjectModel;
namespace ReferralApp129;

public partial class MyDealsScreen : ContentPage
{
    private ObservableCollection<ReferralDeal> _referralDeals;

    public MyDealsScreen()
    {
        InitializeComponent();
        _referralDeals = new ObservableCollection<ReferralDeal>();

        // Set the binding context to this page
        BindingContext = this;

        // Load deals when the page appears
        LoadDealsAsync();
    }

    public ObservableCollection<ReferralDeal> ReferralDeals
    {
        get => _referralDeals;
        set
        {
            _referralDeals = value;
            OnPropertyChanged(nameof(ReferralDeals));
        }
    }

    private async Task LoadDealsAsync()
    {
        try
        {
            string query = @"SELECT 
                DealID, DealDescription, ReferrerPayment, ReferreeDeal, ExpirationDate
                FROM Deals
                WHERE CompanyID = @UserID";

            var parameters = new Dictionary<string, object>
            {
                { "@UserID", UserSession.Instance.UserID }
            };

            var dealsResult = await SQLHelper.ExecuteQueryAsync(query, parameters);

            var deals = new ObservableCollection<ReferralDeal>();
            foreach (var dealRow in dealsResult)
            {
                deals.Add(new ReferralDeal
                {
                    DealID = dealRow["DealID"] != DBNull.Value ? Convert.ToInt32(dealRow["DealID"]) : 0,
                    Title = dealRow["DealDescription"]?.ToString() ?? string.Empty,
                    Subtitle = $"${dealRow["ReferrerPayment"]?.ToString() ?? "0"} payment",
                    DollarAmount = dealRow["ReferreeDeal"]?.ToString() ?? "0",
                    ExpirationDate = dealRow["ExpirationDate"] != DBNull.Value
                        ? $"Expires {((DateTime)dealRow["ExpirationDate"]).ToString("MMM dd, yyyy")}"
                        : "No expiration date"
                });
            }

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                ReferralDeals = deals;
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading deals: {ex.Message}");
            await DisplayAlert("Error", "Unable to load deals", "OK");
        }
    }

    private async void OnDealSelected(object sender, EventArgs e)
    {
        
    }
}