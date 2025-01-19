using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace ReferralApp115
{
    public class LocationService
    {
        private readonly IGeolocation geolocation;
        private readonly IGeocoding geocoding;

        private static string CachedLocationString { get; set; }
        private static Location CachedCoordinates { get; set; }
        private static DateTime? LastLocationUpdate { get; set; }
        private static readonly TimeSpan LocationCacheExpiration = TimeSpan.FromMinutes(5);
        private const int MaxRetries = 3;
        private const int RetryDelayMs = 1000; // 1 second delay between retries

        public LocationService(IGeolocation geolocation, IGeocoding geocoding)
        {
            this.geolocation = geolocation;
            this.geocoding = geocoding;
        }

        public async Task<string> GetLocationAsync()
        {
            // Check if we have a cached location that's still valid
            if (!string.IsNullOrEmpty(CachedLocationString) &&
                LastLocationUpdate.HasValue &&
                DateTime.Now - LastLocationUpdate.Value < LocationCacheExpiration &&
                !CachedLocationString.Contains("Error"))  // Don't use cache if it contains an error
            {
                return CachedLocationString;
            }

            for (int attempt = 0; attempt < MaxRetries; attempt++)
            {
                try
                {
                    if (attempt > 0)
                    {
                        await Task.Delay(RetryDelayMs);
                    }

                    var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                    if (status != PermissionStatus.Granted)
                    {
                        status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                        if (status != PermissionStatus.Granted)
                        {
                            CachedLocationString = "Please enable location services to see nearby businesses";
                            return CachedLocationString;
                        }
                    }

                    var location = await geolocation.GetLocationAsync(new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.Medium,
                        Timeout = TimeSpan.FromSeconds(10)  // Increased timeout
                    });

                    if (location != null)
                    {
                        CachedCoordinates = location;

                        var placemarks = await geocoding.GetPlacemarksAsync(location.Latitude, location.Longitude);
                        var placemark = placemarks?.FirstOrDefault();
                        if (placemark != null)
                        {
                            CachedLocationString = $"{placemark.Locality}, {placemark.AdminArea}";
                            LastLocationUpdate = DateTime.Now;
                            return CachedLocationString;
                        }

                        // If we got coordinates but couldn't get the city name
                        CachedLocationString = "Current Location";
                        LastLocationUpdate = DateTime.Now;
                        return CachedLocationString;
                    }

                    // If we've tried all attempts and still can't get a location
                    if (attempt == MaxRetries - 1)
                    {
                        CachedLocationString = "Unable to determine location";
                        return CachedLocationString;
                    }
                }
                catch (Exception ex)
                {
                    // Log the error for debugging
                    Console.WriteLine($"Location error on attempt {attempt + 1}: {ex}");

                    // If it's the last retry, return a user-friendly message
                    if (attempt == MaxRetries - 1)
                    {
                        // If we have a previous valid cached location, use it
                        if (!string.IsNullOrEmpty(CachedLocationString) &&
                            !CachedLocationString.Contains("Error") &&
                            !CachedLocationString.Contains("Unable"))
                        {
                            return $"{CachedLocationString} (Last Known)";
                        }

                        CachedLocationString = "Unable to determine location";
                        return CachedLocationString;
                    }
                }
            }

            return "Unable to determine location";
        }

        public async Task<Location> GetCurrentLocationCoordinatesAsync()
        {
            // Check if we have cached coordinates that are still valid
            if (CachedCoordinates != null &&
                LastLocationUpdate.HasValue &&
                DateTime.Now - LastLocationUpdate.Value < LocationCacheExpiration)
            {
                return CachedCoordinates;
            }

            for (int attempt = 0; attempt < MaxRetries; attempt++)
            {
                try
                {
                    if (attempt > 0)
                    {
                        await Task.Delay(RetryDelayMs);
                    }

                    var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                    if (status != PermissionStatus.Granted)
                    {
                        status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                        if (status != PermissionStatus.Granted)
                            throw new Exception("Location permissions are required to show nearby businesses");
                    }

                    var location = await geolocation.GetLocationAsync(new GeolocationRequest
                    {
                        DesiredAccuracy = GeolocationAccuracy.Medium,
                        Timeout = TimeSpan.FromSeconds(10)
                    });

                    if (location != null)
                    {
                        CachedCoordinates = location;
                        LastLocationUpdate = DateTime.Now;
                        return location;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error getting coordinates on attempt {attempt + 1}: {ex}");

                    if (attempt == MaxRetries - 1)
                    {
                        // If we have cached coordinates, use them as a fallback
                        if (CachedCoordinates != null)
                        {
                            return CachedCoordinates;
                        }
                        throw new Exception("Unable to determine your location. Please check your device's location settings.");
                    }
                }
            }

            throw new Exception("Unable to determine your location. Please check your device's location settings.");
        }

        // Method to force refresh the cached location
        public async Task<string> RefreshLocationAsync()
        {
            CachedLocationString = null;
            CachedCoordinates = null;
            LastLocationUpdate = null;
            return await GetLocationAsync();
        }


        public async Task<double> GetDistanceToAddressInMilesAsync(string address)
        {
            try
            {
                // Get current location
                var currentLocation = await GetCurrentLocationCoordinatesAsync();
                if (currentLocation == null)
                    throw new Exception("Current location not available");

                // Geocode the address
                var locations = await geocoding.GetLocationsAsync(address);
                var addressLocation = locations?.FirstOrDefault();
                if (addressLocation == null)
                    throw new Exception("Unable to geocode address");

                // Calculate distance
                return CalculateDistance(
                    currentLocation.Latitude, currentLocation.Longitude,
                    addressLocation.Latitude, addressLocation.Longitude);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calculating distance: {ex.Message}");
            }
        }

        private double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
        {
            const double radiusEarthMiles = 3959; // Earth's radius in miles

            var dLat = ToRad(lat2 - lat1);
            var dLon = ToRad(lon2 - lon1);
            var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                    Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                    Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return radiusEarthMiles * c;
        }

        private double ToRad(double degrees)
        {
            return degrees * (Math.PI / 180);
        }
    }
}