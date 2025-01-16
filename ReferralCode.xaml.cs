namespace ReferralApp110;

public partial class ReferralCode : ContentPage
{
    public ReferralCode(string businessName, string subtitle, string amount, string expirationDate)
    {
        InitializeComponent();

        BindingContext = new
        {
            BusinessName = businessName,
            BusinessAddress = subtitle,  // Using subtitle as the address
            CouponCode = GenerateCode(),
            AmountOff = amount,
            ExpirationDate = expirationDate
        };
    }
    private string GenerateCode()
    {
        // Create a random number generator
        Random random = new Random();

        // Generate 3 random uppercase letters
        string letters = new string(Enumerable.Range(0, 3)
            .Select(_ => (char)('A' + random.Next(26)))
            .ToArray());

        // Generate 3 random numbers
        string numbers = random.Next(1000).ToString("D3");

        // Combine letters and numbers
        return letters + numbers;
    }
}
