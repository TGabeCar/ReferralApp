namespace ReferralApp106
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();

            PopulateUserCard();
        }
        private void PopulateUserCard()
        {
            // Set the label texts
            lblUserName.Text = "Trent C";
            lblUserTitle.Text = "Level: Local BA";
            lblAdditionalInfo1.Text = "";
            lblAdditionalInfo2.Text = "Location: Chattanooga";

            // Set the profile picture
            imgProfile.Source = "dotnet_bot.png";
        }
        private async void OnButtonClicked(object sender, EventArgs e)
        {

        }
    }

}
