namespace ReferralApp123;

public partial class RedeemCode : ContentPage
{
	public RedeemCode()
	{
		InitializeComponent();
	}
    private async void RedeemButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CodeEntry.Text))
        {
            await DisplayAlert("Error", "Please enter a code", "OK");
            return;
        }
        try
        {
            string query = @"UPDATE CouponUsage 
                       SET ReferreeID = @ReferreeID 
                       WHERE UniqueCode = @UniqueCode 
                       AND IsActive = 1 
                       AND (ReferreeID IS NULL OR ReferreeID = '')";
            var parameters = new Dictionary<string, object>
        {
            { "@ReferreeID", UserSession.Instance.UserID },
            { "@UniqueCode", CodeEntry.Text.Trim() }
        };
            int rowsAffected = await SQLHelper.ExecuteNonQueryAsync(query, parameters);
            if (rowsAffected > 0)
            {
                await DisplayAlert("Success", "Code redeemed successfully!", "OK");

                // Send message with specific type like MainPage does
                MessagingCenter.Send<RedeemCode>(this, ReferencesPage.ReloadSection1Message);

                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Error", "Invalid or already used code", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "An error occurred while redeeming the code", "OK");
        }
    }
}