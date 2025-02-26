using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Xml.Linq;

namespace ReferralApp128;

public partial class CompanyBrowser : ContentPage
{
    public ObservableCollection<Company> Companies { get; set; }
    private readonly CompanyService _companyService;  // Changed from ICompanyService
    private readonly LocationService _locationService;
    private readonly SemaphoreSlim _throttler;
    private const int MaxConcurrency = 5;
    private bool _isInitialized = false;

    public CompanyBrowser(CompanyService companyService, LocationService locationService)
    {
        InitializeComponent();
        _companyService = companyService;
        _locationService = locationService;
        _throttler = new SemaphoreSlim(MaxConcurrency);

        Companies = new ObservableCollection<Company>();
        catalogCollectionView.ItemsSource = Companies;

        // Make sure content is visible by default after first load
        MainContent.IsVisible = true;
        LoadingOverlay.IsVisible = false;

        // Subscribe to favorites changed message
        MessagingCenter.Subscribe<CompanyDetails, int>(this, "FavoritesChanged", async (sender, companyId) =>
        {
            var company = Companies.FirstOrDefault(c => c.UserId == companyId);
            if (company != null)
            {
                company.IsFavorite = await _companyService.IsFavoriteAsync(UserSession.Instance.UserID, companyId);
            }
        });

        // Also subscribe to favorites changed from MainPage
        MessagingCenter.Subscribe<MainPage, int>(this, "FavoritesChanged", async (sender, companyId) =>
        {
            var company = Companies.FirstOrDefault(c => c.UserId == companyId);
            if (company != null)
            {
                company.IsFavorite = await _companyService.IsFavoriteAsync(UserSession.Instance.UserID, companyId);
            }
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        MessagingCenter.Unsubscribe<CompanyDetails, int>(this, "FavoritesChanged");
        MessagingCenter.Unsubscribe<MainPage, int>(this, "FavoritesChanged");
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_isInitialized)
        {
            await InitializePageAsync();
            _isInitialized = true;
        }
        else
        {
            // Update favorite status of all companies when returning to the page
            foreach (var company in Companies)
            {
                company.IsFavorite = await _companyService.IsFavoriteAsync(UserSession.Instance.UserID, company.UserId);
            }
        }
    }

    private async Task InitializePageAsync()
    {
        try
        {
            // Show loading overlay
            LoadingOverlay.IsVisible = true;
            LoadingOverlay.Opacity = 1;  // Ensure full opacity at start
            MainContent.IsVisible = false;

            // Load both location and data simultaneously
            await Task.WhenAll(
                LoadInitialLocationAsync(),
                LoadInitialDataAsync()
            );

            // Fade out loading overlay and fade in content
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                MainContent.IsVisible = true;
                MainContent.Opacity = 0;  // Start with content invisible

                // Fade out loading overlay while fading in content
                await Task.WhenAll(
                    LoadingOverlay.FadeTo(0, 250),
                    MainContent.FadeTo(1, 250)
                );

                // Hide loading overlay after fade completes
                LoadingOverlay.IsVisible = false;
            });
        }
        catch (Exception ex)
        {
            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await LoadingOverlay.FadeTo(0, 250);
                LoadingOverlay.IsVisible = false;
                MainContent.IsVisible = true;
                await DisplayAlert("Error", "Unable to load data. Please try again.", "OK");
            });
            Console.WriteLine($"Error initializing page: {ex.Message}");
        }
    }

    private async Task LoadInitialLocationAsync()
    {
        try
        {
            var location = await _locationService.GetLocationAsync();
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                if (!string.IsNullOrEmpty(location) && location != "Location unavailable")
                {
                    CurrentLocationLabel.Text = location;
                }
                else
                {
                    CurrentLocationLabel.Text = "Location unavailable";
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading location: {ex.Message}");
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                CurrentLocationLabel.Text = "Location unavailable";
            });
        }
    }

    private async Task LoadInitialDataAsync()
    {
        try
        {
            await LoadCompaniesAsync();
            await LoadLocationAndImagesSequentiallyAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading initial data: {ex.Message}");
            throw;
        }
    }

    // Update InitializePageAsync to set initial favorite status
    private async Task LoadCompaniesAsync()
    {
        try
        {
            var companies = await _companyService.GetCompaniesListAsync();
            foreach (var company in companies)
            {
                // Check if company is favorited
                company.IsFavorite = await _companyService.IsFavoriteAsync(UserSession.Instance.UserID, company.UserId);
                Companies.Add(company);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading companies: {ex.Message}");
            throw;
        }
    }

    private async Task LoadLocationAndImagesSequentiallyAsync()
    {
        try
        {
            // Only need to update locations now as images are loaded with initial data
            await _companyService.UpdateCompanyLocationsBatchAsync(Companies);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading location data: {ex.Message}");
        }
    }

    private async void OnItemClicked(object sender, EventArgs e)
    {
        var frame = sender as Frame;
        var selectedCompany = frame?.BindingContext as Company;

        if (selectedCompany != null)
        {
            try
            {
                // Show loading indicator
                IsBusy = true;

                // Pre-fetch company details before navigation
                var companyDetails = await _companyService.GetCompanyDetailsAsync(selectedCompany.UserId);

                // Cache the result
                CompanyCache.SetCompanyDetails(selectedCompany.UserId, companyDetails);

                // Navigate after data is ready
                await Shell.Current.GoToAsync($"{RouteManager.CompanyDetails}?companyId={selectedCompany.UserId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error navigating to details page: {ex.Message}");
                await DisplayAlert("Error", "Unable to open company details.", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }

    private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        // Implement search functionality here
        // This is left as a TODO for future implementation
    }

    private void OnChangeLocationClicked(object sender, EventArgs e)
    {
        // Implement location change functionality here
        // This is left as a TODO for future implementation
    }
    private async void OnStarTapped(object sender, EventArgs e)
    {
        if (sender is ImageButton imageButton && imageButton.BindingContext is Company company)
        {
            try
            {
                imageButton.IsEnabled = false;

                if (company.IsFavorite)
                {
                    await _companyService.RemoveFavoriteAsync(UserSession.Instance.UserID, company.UserId);
                    company.IsFavorite = false;
                }
                else
                {
                    await _companyService.AddFavoriteAsync(UserSession.Instance.UserID, company.UserId);
                    company.IsFavorite = true;
                }

                // Notify other pages that favorites have changed
                MessagingCenter.Send(this, "FavoritesChanged", company.UserId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating favorite: {ex.Message}");
                await DisplayAlert("Error", "Unable to update favorite status", "OK");
            }
            finally
            {
                imageButton.IsEnabled = true;
            }
        }
    }

}