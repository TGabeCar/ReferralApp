using System.Collections.ObjectModel;

namespace ReferralApp115;

public partial class ReferencesPage : ContentPage
{
    public ObservableCollection<ReferenceItem> Section1Items { get; set; }
    public ObservableCollection<ReferenceItem> Section2Items { get; set; }

    public ReferencesPage()
    {
        InitializeComponent();

        // Initialize collections
        Section1Items = new ObservableCollection<ReferenceItem>
        {
            new ReferenceItem {Title = "Calliope", Subtitle = "Suzanne Z", DollarAmount = "$5.00 off", ExpirationDate = "Expires: 12/31/2024"},
            new ReferenceItem {Title = "Pizza Bros", Subtitle = "Tyler S", DollarAmount = "Free Appetizer", ExpirationDate = "Expires: 12/31/2024"},
            new ReferenceItem {Title = "Pizza Bros", Subtitle = "Bob A", DollarAmount = "30% off", ExpirationDate = "Expires: 04/31/2024"},
            new ReferenceItem {Title = "Circle K", Subtitle = "John S", DollarAmount = "20% off", ExpirationDate = "Expires: 02/31/2024"},
            new ReferenceItem {Title = "Real Estate Agency", Subtitle = "Eric G", DollarAmount = "$2.50 off", ExpirationDate = "Expires: 01/31/2024"},
            new ReferenceItem {Title = "Tire Dealership", Subtitle = "Bill W", DollarAmount = "$20.00 off", ExpirationDate = "Expires: 01/31/2024"},
            new ReferenceItem {Title = "Helicopter Tours", Subtitle = "Elizabeth H", DollarAmount = "$5.00 off", ExpirationDate = "Expires: 31/31/2024"},
            new ReferenceItem {Title = "Business Sixteen", Subtitle = "Johnny S", DollarAmount = "$1.00 off", ExpirationDate = "Expires: 01/31/2024"},
            // Add more items as needed
        };

        Section2Items = new ObservableCollection<ReferenceItem>
        {
            new ReferenceItem { Title = "Pizza Bros", Subtitle = "Bob A", DollarAmount = "+$2.50", ExpirationDate = "Expires: 01/31/2024" },
            new ReferenceItem { Title = "Calliope", Subtitle = "John S", DollarAmount = "+$4.25", ExpirationDate = "Expires: 02/31/2024" },
            new ReferenceItem {Title = "Helicopter Tours", Subtitle = "Eric G", DollarAmount = "+$5.00", ExpirationDate = "Expires: 01/31/2024"},
            new ReferenceItem {Title = "Circle K", Subtitle = "Bill W", DollarAmount = "+$0.75", ExpirationDate = "Expires: 12/31/2024"},
            new ReferenceItem {Title = "Real Estate Agency", Subtitle = "Suzie Q", DollarAmount = "+$50.00", ExpirationDate = "Expires: 12/31/2024"},
            new ReferenceItem {Title = "Auto Dealership", Subtitle = "Elizabeth H", DollarAmount = "+$32.67", ExpirationDate = "Expires: 02/31/2024"},
            new ReferenceItem {Title = "Insurance Company", Subtitle = "Jeremy G", DollarAmount = "+$25.00", ExpirationDate = "Expires: 03/31/2024"},
            new ReferenceItem {Title = "Tire Dealership", Subtitle = "Johnny S", DollarAmount = "+$7.00", ExpirationDate = "Expires: 01/31/2024"},
            // Add more items as needed
        };

        // Bind the collections to the CollectionViews
        section1CollectionView.ItemsSource = Section1Items;
        section2CollectionView.ItemsSource = Section2Items;

    }

    private async void OnButtonClicked(object sender, EventArgs e)
    {
        // Get the button that was clicked
        var button = sender as ImageButton;

        // Find the context (the item) of the button
        var item = button?.BindingContext as ReferenceItem;

        if (item != null)
        {
            // Display the title and subtitle, you can show them in a dialog or a label for example
            await DisplayAlert("Item Details", $"Title: {item.Title}\nSubtitle: {item.Subtitle}", "OK");
        }
    }
    private async void OnReferralButtonClicked(object sender, EventArgs e)
    {
        // Get the button that was clicked
        var button = sender as ImageButton;

        // Find the context (the item) of the button
        var item = button?.BindingContext as ReferenceItem;

        if (item != null)
        {
            // Create the ReferralCode page with the item's data
            var referralCodePage = new ReferralCode(
                item.Title,
                item.Subtitle,
                item.DollarAmount,
                item.ExpirationDate
            );

            // Navigate to the page
            await Navigation.PushAsync(referralCodePage);
        }
    }
    private async void OnNewReferralClicked(object sender, EventArgs e)
    {
        //Navigation.PushAsync(new CompanyBrowser());
        await Shell.Current.GoToAsync("//ExploreTab");
    }
    private void OnButtonPressed(object sender, EventArgs e)
    {
        var button = (Button)sender;
        //button.Opacity = 0.7; // Slightly darken the button when pressed
        button.BackgroundColor = Color.FromArgb("#b0a2e0"); // Set to hex value
    }

    private void OnButtonReleased(object sender, EventArgs e)
    {
        var button = (Button)sender;
        //button.Opacity = 1; // Restore original opacity
        button.BackgroundColor = Colors.White;
    }
}
public class ReferenceItem
{
    public string Title { get; set; }
    public string Subtitle { get; set; }
    public string DollarAmount { get; set; }
    public string ExpirationDate { get; set; }
}
