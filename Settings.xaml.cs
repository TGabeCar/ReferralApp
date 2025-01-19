namespace ReferralApp115;

public partial class Settings : ContentPage
{
    string email = string.Empty;
    public Settings()
    {
        InitializeComponent();

        email = UserSession.Instance.Email;

        Populate();
    }

    private void Populate()
    {
        lblName.Text = UserSession.Instance.FullName;
        lblEmail.Text = email;
    }

    private void OnDefaultClicked(object sender, EventArgs e)
    {
        // Add your logic here
    }
    private async void OnEditProfileClicked(object sender, EventArgs e)
    {
        try
        {
            // Pick a photo from the gallery
            var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Please select a photo"
            });

            if (result != null)
            {
                // Read the file into a byte array
                byte[] imageBytes;
                using (var stream = await result.OpenReadAsync())
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await stream.CopyToAsync(memoryStream);
                        imageBytes = memoryStream.ToArray();
                    }
                }

                // Convert the byte array to a hexadecimal string
                string hexString = "0x" + BitConverter.ToString(imageBytes).Replace("-", "");

                // Update the database with the new profile picture
                string query = "UPDATE Users SET ProfilePicture = CONVERT(varbinary(max), @ProfilePicture, 1) WHERE Email = @Email";
                var parameters = new Dictionary<string, object>
                {
                    { "@ProfilePicture", "0x89504E470D0A1A0A0000000D4948445200000100000001000100000000740995CB0000000274524E5300007693CD38000000434944415468DEEDD6B10900201004C1EBDCCE7DC1C8440C0403998DA7804D965ACD7A76010000000000000000DC803A0400000000C06FC0050100000000000000F00A0CD6856132F7191D430000000049454E44AE426082" },
                    { "@Email", email }
                };
                await SQLHelper.ExecuteNonQueryAsync(query, parameters);
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }
    private void OnLogOutClicked(object sender, EventArgs e)
    {
        // Clear login state
        Preferences.Set("IsLoggedIn", false);
        Preferences.Clear("UserEmail");

        // Redirect to login page
        Application.Current.MainPage = new NavigationPage(new LoginPage());
    }

}
