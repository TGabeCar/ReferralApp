using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;

namespace ReferralApp111
{
    public class LocationService
    {
        private readonly IGeolocation geolocation;
        private readonly IGeocoding geocoding;

        public LocationService(IGeolocation geolocation, IGeocoding geocoding)
        {
            this.geolocation = geolocation;
            this.geocoding = geocoding;
        }

        public async Task<string> GetLocationAsync()
        {
            try
            {
                var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                {
                    status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                    if (status != PermissionStatus.Granted)
                        return "Location permission denied";
                }

                var location = await geolocation.GetLocationAsync(new GeolocationRequest
                {
                    DesiredAccuracy = GeolocationAccuracy.Medium,
                    Timeout = TimeSpan.FromSeconds(5)
                });

                if (location != null)
                {
                    var placemarks = await geocoding.GetPlacemarksAsync(location.Latitude, location.Longitude);
                    var placemark = placemarks?.FirstOrDefault();
                    if (placemark != null)
                        return $"{placemark.Locality}, {placemark.AdminArea}";
                    return $"Location found but city unknown";
                }
                return "Location not available";
            }
            catch (Exception ex)
            {
                return $"Error getting location: {ex.Message}";
            }
        }

        public async Task<Location> GetCurrentLocationCoordinatesAsync()
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                if (status != PermissionStatus.Granted)
                    throw new Exception("Location permission denied");
            }

            return await geolocation.GetLocationAsync(new GeolocationRequest
            {
                DesiredAccuracy = GeolocationAccuracy.Medium,
                Timeout = TimeSpan.FromSeconds(5)
            });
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