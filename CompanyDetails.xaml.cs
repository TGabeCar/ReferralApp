//using Microsoft.UI.Xaml.Controls.Primitives;
using System.Collections.ObjectModel;
using System.Text.Json;
namespace ReferralApp115;
[QueryProperty(nameof(SelectedItemJson), "selectedItem")]
public partial class CompanyDetails : ContentPage
{
    private string _selectedItemJson;
    public string SelectedItemJson
    {
        get => _selectedItemJson;
        set
        {
            _selectedItemJson = value;
            if (!string.IsNullOrEmpty(_selectedItemJson))
            {
                try
                {
                    var dto = JsonSerializer.Deserialize<CatalogItemDto>(_selectedItemJson);
                    var selectedItem = dto.ToCatalogItem();
                    BindingContext = selectedItem;
                    Section1Items = selectedItem.ReferralDeals;
                    section1CollectionView.ItemsSource = Section1Items;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deserializing item: {ex.Message}");
                    // Handle error appropriately
                }
            }
        }
    }

    public ObservableCollection<ReferenceItem> Section1Items { get; set; }

    public CompanyDetails()
    {
        InitializeComponent();
    }
    private async void OnButtonClicked(object sender, EventArgs e)
    {
        // Get the frame that was tapped
        var frame = sender as Frame;
        // Find the context (the item) of the frame
        var item = frame?.BindingContext as ReferenceItem;
        if (item != null)
        {
            // Get the company title from the page's BindingContext
            var companyTitle = (BindingContext as CatalogItem)?.Title ?? "our restaurant";

            // Create the message to share using the dynamic company title
            var message = $"Hi there! \r\n\r\nI have a great deal for you at {companyTitle}! You can get {item.DollarAmount} just by using this referral.\r\n\r\nHere's how:\r\n1.) Click this link to get started: [https://play.google.com/store/apps/details?id=com.DirectPaidReferral.android&hl=en_US].\r\n2.) Use my code REF123 when you visit.\r\n3.) Enjoy your discount before it {item.ExpirationDate.ToLower()}! \r\n\r\nIt's quick, easy, and a great way to save on your next visit to {companyTitle}. Give it a try!";

            // Use the Share class to open the share sheet
            await Share.RequestAsync(new ShareTextRequest
            {
                Text = message,
                Title = "Share Item Details"
            });
        }
    }
    private void OnCancelButtonClicked(object sender, EventArgs e)
    {
        // Navigate back to the previous page
        Navigation.PopAsync();
    }
}