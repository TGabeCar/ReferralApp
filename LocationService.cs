using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace ReferralApp129
{
    public class LocationService
    {
        private readonly IGeolocation _geolocation;
        private readonly IGeocoding _geocoding;
        private static Location _cachedLocation;
        private static string _cachedLocationString;

        public LocationService(IGeolocation geolocation, IGeocoding geocoding)
        {
            _geolocation = geolocation;
            _geocoding = geocoding;
        }

        public async Task<string> GetLocationAsync()
        {
            try
            {
                // Return cached location string if available
                if (!string.IsNullOrEmpty(_cachedLocationString))
                {
                    return _cachedLocationString;
                }

                var location = await GetCurrentLocationCoordinatesAsync();
                if (location == null)
                {
                    return "Location unavailable";
                }

                var placemarks = await _geocoding.GetPlacemarksAsync(location);
                var placemark = placemarks?.FirstOrDefault();

                if (placemark != null)
                {
                    var city = !string.IsNullOrEmpty(placemark.Locality) ? placemark.Locality : placemark.SubAdminArea;
                    var state = placemark.AdminArea;

                    if (!string.IsNullOrEmpty(city) && !string.IsNullOrEmpty(state))
                    {
                        _cachedLocationString = $"{city}, {state}";
                        return _cachedLocationString;
                    }
                }

                return "Location unavailable";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting location: {ex.Message}");
                return "Location unavailable";
            }
        }

        public async Task<Location> GetCurrentLocationCoordinatesAsync()
        {
            try
            {
                // Return cached location if available
                if (_cachedLocation != null)
                {
                    return _cachedLocation;
                }

                var request = new GeolocationRequest(
                    GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(5));

                _cachedLocation = await _geolocation.GetLocationAsync(request);
                return _cachedLocation;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting current location coordinates: {ex.Message}");
                return null;
            }
        }

        public async Task<double> GetDistanceToAddressInMilesAsync(string address)
        {
            try
            {
                var currentLocation = await GetCurrentLocationCoordinatesAsync();
                if (currentLocation == null)
                {
                    throw new Exception("Current location not available");
                }

                var locations = await _geocoding.GetLocationsAsync(address);
                var destinationLocation = locations?.FirstOrDefault();
                if (destinationLocation == null)
                {
                    throw new Exception("Could not geocode address");
                }

                return Location.CalculateDistance(
                    currentLocation,
                    destinationLocation,
                    DistanceUnits.Miles);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating distance to address: {ex.Message}");
                throw;
            }
        }
    }
}