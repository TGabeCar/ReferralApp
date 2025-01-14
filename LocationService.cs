using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Devices.Sensors;


namespace ReferralApp108
{
    public class LocationService
    {
        private IGeolocation geolocation;
        private IGeocoding geocoding;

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
    }

}
