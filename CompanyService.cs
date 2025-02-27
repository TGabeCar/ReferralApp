using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using System.Collections.ObjectModel;


namespace ReferralApp129
{
    public interface ICompanyService
    {
        Task<IEnumerable<Company>> GetCompaniesListAsync();
        Task<Company> GetCompanyDetailsAsync(int companyId);
        Task UpdateCompanyLocationsBatchAsync(IEnumerable<Company> companies);
        Task UpdateCompanyLocationDataAsync(Company company);
    }

    public class CompanyService : ICompanyService
    {
        private readonly LocationService _locationService;
        private const int MaxRetries = 3;
        private const int RetryDelayMs = 1000;

        public CompanyService(LocationService locationService)
        {
            _locationService = locationService;
        }

        public async Task<IEnumerable<Company>> GetCompaniesListAsync()
        {
            var companies = new List<Company>();

            try
            {
                // Get all data including profile pictures in a single query
                string query = @"SELECT TOP 25 
                    u.UserID, u.FullName, u.Description, u.Email, u.HoursOfOperation, 
                    u.Address, u.ProfilePicture
                    FROM Users u
                    WHERE u.UserType = 'Referrant'";

                var usersResult = await SQLHelper.ExecuteQueryAsync(query);

                // Process all companies in parallel
                var tasks = usersResult.Select(async userRow =>
                {
                    int userId = Convert.ToInt32(userRow["UserID"]);
                    string hoursString = userRow["HoursOfOperation"]?.ToString();
                    bool hasHours = !string.IsNullOrEmpty(hoursString);

                    ImageSource imageSource = "default_placeholder_image";
                    if (userRow.TryGetValue("ProfilePicture", out object profilePictureData) &&
                        profilePictureData != DBNull.Value)
                    {
                        byte[] binaryData = (byte[])profilePictureData;
                        imageSource = ImageSource.FromStream(() => new MemoryStream(binaryData));
                    }

                    return new Company
                    {
                        UserId = userId,
                        Title = userRow["FullName"]?.ToString() ?? string.Empty,
                        Description = userRow["Description"]?.ToString() ?? string.Empty,
                        Miles = "Loading...",
                        Hours = hoursString ?? string.Empty,
                        IsOpen = hasHours && BusinessHoursUtility.IsCurrentlyOpen(hoursString),
                        HasHours = hasHours,
                        ImageSource = imageSource,
                        Address = userRow["Address"]?.ToString(),
                        ReferralDeals = await GetCompanyDealsAsync(userId)
                    };
                });

                companies.AddRange(await Task.WhenAll(tasks));
                return companies;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading companies list: {ex.Message}");
                throw;
            }
        }

        private async Task<ObservableCollection<ReferralDeal>> GetCompanyDealsAsync(int companyId)
        {
            var referralDeals = new ObservableCollection<ReferralDeal>();
            try
            {
                string query = @"SELECT 
                    DealID, DealDescription, ReferrerPayment, ReferreeDeal, ExpirationDate 
                    FROM Deals 
                    WHERE CompanyID = @CompanyID";

                var parameters = new Dictionary<string, object>
                {
                    { "@CompanyID", companyId }
                };

                var dealsResult = await SQLHelper.ExecuteQueryAsync(query, parameters);

                foreach (var dealRow in dealsResult)
                {
                    referralDeals.Add(new ReferralDeal
                    {
                        DealID = dealRow["DealID"] != DBNull.Value ? Convert.ToInt32(dealRow["DealID"]) : 0,
                        Title = dealRow["DealDescription"]?.ToString() ?? string.Empty,
                        Subtitle = $"${dealRow["ReferrerPayment"]?.ToString() ?? "0"} payment",
                        DollarAmount = dealRow["ReferreeDeal"]?.ToString() ?? "0",
                        ExpirationDate = dealRow["ExpirationDate"] != DBNull.Value
                            ? $"Expires {((DateTime)dealRow["ExpirationDate"]).ToString("MMM dd, yyyy")}"
                            : "No expiration date"
                    });
                }

                if (referralDeals.Count == 0)
                {
                    referralDeals.Add(new ReferralDeal
                    {
                        DealID = 0,
                        Title = "Default Offer",
                        Subtitle = "$2.00 payment",
                        DollarAmount = "$5.00 off",
                        ExpirationDate = "Expires after 30 days"
                    });
                }

                return referralDeals;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading company deals: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateCompanyLocationsBatchAsync(IEnumerable<Company> companies)
        {
            var tasks = companies.Select(async company =>
            {
                if (string.IsNullOrEmpty(company.Address))
                {
                    company.Miles = "Distance unavailable";
                    return;
                }

                for (int retry = 0; retry < MaxRetries; retry++)
                {
                    try
                    {
                        double distance = await _locationService.GetDistanceToAddressInMilesAsync(company.Address);
                        await MainThread.InvokeOnMainThreadAsync(() =>
                        {
                            company.Miles = $"{distance:F1} miles away";
                        });
                        return;
                    }
                    catch (Exception ex)
                    {
                        if (retry == MaxRetries - 1)
                        {
                            Console.WriteLine($"Failed to update location after {MaxRetries} attempts for {company.Title}: {ex.Message}");
                            await MainThread.InvokeOnMainThreadAsync(() =>
                            {
                                company.Miles = "Distance unavailable";
                            });
                        }
                        else
                        {
                            await Task.Delay(RetryDelayMs);
                        }
                    }
                }
            });

            await Task.WhenAll(tasks);
        }

        public async Task<Company> GetCompanyDetailsAsync(int companyId)
        {
            try
            {
                string query = @"SELECT 
                    UserID, FullName, Description, Email, HoursOfOperation,
                    Website, ReviewLink, PhoneNumber, Address, ProfilePicture
                    FROM Users 
                    WHERE UserID = @UserID";

                var parameters = new Dictionary<string, object>
                {
                    { "@UserID", companyId }
                };

                var result = await SQLHelper.ExecuteQueryAsync(query, parameters);
                if (!result.Any())
                {
                    throw new KeyNotFoundException($"Company with ID {companyId} not found.");
                }

                var row = result.First();
                string hoursString = row["HoursOfOperation"]?.ToString();
                bool hasHours = !string.IsNullOrEmpty(hoursString);

                ImageSource imageSource = "default_placeholder_image";
                if (row.TryGetValue("ProfilePicture", out object profilePictureData) &&
                    profilePictureData != DBNull.Value)
                {
                    byte[] binaryData = (byte[])profilePictureData;
                    imageSource = ImageSource.FromStream(() => new MemoryStream(binaryData));
                }

                var company = new Company
                {
                    UserId = companyId,
                    Title = row["FullName"]?.ToString() ?? string.Empty,
                    Description = row["Description"]?.ToString() ?? string.Empty,
                    Hours = hoursString ?? string.Empty,
                    HasHours = hasHours,
                    IsOpen = hasHours && BusinessHoursUtility.IsCurrentlyOpen(hoursString),
                    ImageSource = imageSource,
                    Website = row["Website"]?.ToString(),
                    ReviewLink = row["ReviewLink"]?.ToString(),
                    PhoneNumber = row["PhoneNumber"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    HoursArray = BusinessHoursUtility.ParseHoursString(hoursString).HoursArray,
                    ReferralDeals = await GetCompanyDealsAsync(companyId)
                };

                // Calculate distance if address is available
                await UpdateCompanyLocationDataAsync(company);

                return company;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading company details: {ex.Message}");
                throw;
            }
        }

        public async Task UpdateCompanyLocationDataAsync(Company company)
        {
            if (string.IsNullOrEmpty(company.Address))
            {
                company.Miles = "Distance unavailable";
                return;
            }

            try
            {
                double distance = await _locationService.GetDistanceToAddressInMilesAsync(company.Address);
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    company.Miles = $"{distance:F1} miles away";
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating distance for {company.Title}: {ex.Message}");
                company.Miles = "Distance unavailable";
            }
        }
        public async Task<List<Company>> GetUserFavoritesAsync(int userId)
        {
            var favoriteIds = await SQLHelper.GetFavoritesAsync(userId);
            var companies = new List<Company>();

            foreach (var companyId in favoriteIds)
            {
                try
                {
                    var company = await GetCompanyDetailsAsync(companyId);
                    companies.Add(company);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading favorite company {companyId}: {ex.Message}");
                }
            }

            return companies;
        }
        public async Task<List<Company>> GetUserRecentsAsync(int userId)
        {
            var recentIds = await SQLHelper.GetRecentsAsync(userId);
            var companies = new List<Company>();

            foreach (var companyId in recentIds)
            {
                try
                {
                    var company = await GetCompanyDetailsAsync(companyId);
                    companies.Add(company);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error loading favorite company {companyId}: {ex.Message}");
                }
            }

            return companies;
        }


        public async Task AddFavoriteAsync(int userId, int companyId)
        {
            await SQLHelper.AddFavoriteAsync(userId, companyId);
        }

        public async Task RemoveFavoriteAsync(int userId, int companyId)
        {
            await SQLHelper.RemoveFavoriteAsync(userId, companyId);
        }

        public async Task<bool> IsFavoriteAsync(int userId, int companyId)
        {
            return await SQLHelper.IsFavoriteAsync(userId, companyId);
        }
    }
}
