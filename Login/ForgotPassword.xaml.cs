using Microsoft.Maui.ApplicationModel.Communication;
using ReferralApp129.Login;

namespace ReferralApp129;

public partial class ForgotPassword : ContentPage
{
	public ForgotPassword()
	{
		InitializeComponent();
	}
    private async void OnSendResetLinkClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text;
        var firebaseHelper = new FirebaseHelper();

        // Disable the button
        SendResetLinkButton.IsEnabled = false;

        await firebaseHelper.SendPasswordResetEmail(email);

        // Display the message
        MessageLabel.Text = "Password reset link has been sent.";
        MessageLabel.IsVisible = true;

        // Re-enable the button after a delay (optional)
        await Task.Delay(10000);
        SendResetLinkButton.IsEnabled = true;

    }
    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        // Navigate back to the Login page
        await Navigation.PopAsync();
    }
}