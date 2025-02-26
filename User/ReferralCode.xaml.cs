namespace ReferralApp128;
public partial class ReferralCode : ContentPage
{
    public ReferralCode(string businessName, string subtitle, string amount, string expirationDate, string uniqueCode, string status)
    {
        InitializeComponent();
        BindingContext = new
        {
            BusinessName = businessName,
            BusinessAddress = subtitle,
            CouponCode = uniqueCode,
            AmountOff = amount,
            ExpirationDate = expirationDate,
            Status = status
        };
    }
}