using ReferralApp129;

namespace ReferralApp129
{
    public partial class AppShellBusiness : Shell
    {
        public AppShellBusiness()
        {
            InitializeComponent();
            RouteManager.RegisterRoutes();
            Navigating += OnShellNavigating;
            GoToAsync($"//{RouteManager.BusinessHome}");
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
                        e.Cancel();
                        await navigation.PopToRootAsync(false);
                        await GoToAsync(e.Target.Location.ToString());
                    }
                }
            }
        }
    }
}
