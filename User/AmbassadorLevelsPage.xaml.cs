namespace ReferralApp128;

public partial class AmbassadorLevelsPage : ContentPage
{
	public AmbassadorLevelsPage()
	{
		InitializeComponent();
	}
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}