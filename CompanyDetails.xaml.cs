//using Microsoft.UI.Xaml.Controls.Primitives;
using System.Collections.ObjectModel;
using System.Text.Json;
namespace ReferralApp108;
[QueryProperty(nameof(SelectedItemJson), "selectedItem")]
public partial class CompanyDetails : ContentPage
{
    public ObservableCollection<ReferenceItem> Section1Items { get; set; }
    public string SelectedItemJson { get; set; }
    public CompanyDetails()
    {
        InitializeComponent();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!string.IsNullOrEmpty(SelectedItemJson))
        {
            var selectedItem = JsonSerializer.Deserialize<CatalogItem>(SelectedItemJson);
            // Bind the selected item to the page context
            BindingContext = selectedItem;
            // Use the referral deals from the selected item
            Section1Items = selectedItem.ReferralDeals;
            // Bind the collections to the CollectionViews
            section1CollectionView.ItemsSource = Section1Items;
        }
    }
    private async void OnButtonClicked(object sender, EventArgs e)
    {
        // Get the button that was clicked
        var button = sender as ImageButton;
        // Find the context (the item) of the button
        var item = button?.BindingContext as ReferenceItem;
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