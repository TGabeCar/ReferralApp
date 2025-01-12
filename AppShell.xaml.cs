using ReferralApp106;

namespace ReferralApp106
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Register routes for all tabs
            Routing.RegisterRoute("HomeTab", typeof(MainPage));
            Routing.RegisterRoute("ExploreTab", typeof(CompanyBrowser));
            Routing.RegisterRoute("ReferralsTab", typeof(ReferencesPage));
            Routing.RegisterRoute("PaymentsTab", typeof(Payment));
            Routing.RegisterRoute("SettingsTab", typeof(Settings));

            // Register route for CompanyDetailsPage
            Routing.RegisterRoute("CompanyDetailsPage", typeof(CompanyDetails));

            Routing.RegisterRoute("ReferralCode", typeof(ReferralCode));

            Routing.RegisterRoute("Registration", typeof(Registration));

            GoToAsync("//HomeTab");

            // Handle the Navigating event
            Navigating += OnShellNavigating;
        }

        private async void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
        {
            if (e.Source == ShellNavigationSource.ShellSectionChanged)
            {
                var currentItem = CurrentItem;
                if (currentItem?.CurrentItem != null)
                {
                    var navigation = currentItem.CurrentItem.Navigation;
                    if (navigation.NavigationStack.Count > 1)
                    {
                        // Cancel the navigation
                        e.Cancel();

                        // Pop to root for the current tab before navigation completes
                        await navigation.PopToRootAsync(false);

                        // Resume the navigation
                        await GoToAsync(e.Target.Location.ToString());
                    }
                }
            }
        }
    }
}
