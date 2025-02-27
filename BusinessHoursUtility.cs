using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferralApp129
{
    public static class BusinessHoursUtility
    {
        public class BusinessHours
        {
            public string[] HoursArray { get; }
            public bool HasHours { get; }

            public BusinessHours(string hoursString)
            {
                if (string.IsNullOrEmpty(hoursString))
                {
                    HoursArray = new string[7] { "N/A", "N/A", "N/A", "N/A", "N/A", "N/A", "N/A" };
                    HasHours = false;
                }
                else
                {
                    HoursArray = hoursString.Split(';');
                    HasHours = true;
                }
            }
        }

        public static bool IsCurrentlyOpen(string hoursString)
        {
            try
            {
                if (string.IsNullOrEmpty(hoursString))
                    return false;

                var hours = new BusinessHours(hoursString);
                if (!hours.HasHours || hours.HoursArray.Length != 7)
                    return false;

                var currentTime = DateTime.Now;
                var dayOfWeek = (int)currentTime.DayOfWeek;
                int dayIndex = dayOfWeek == 0 ? 6 : dayOfWeek - 1;
                string todayHours = hours.HoursArray[dayIndex];

                return IsOpenDuringSpecifiedHours(todayHours, currentTime);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error calculating open status: {ex.Message}");
                return false;
            }
        }

        private static bool IsOpenDuringSpecifiedHours(string hours, DateTime currentTime)
        {
            if (string.IsNullOrEmpty(hours) ||
                hours.Equals("N/A", StringComparison.OrdinalIgnoreCase) ||
                hours.Equals("Not Available", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (hours.Equals("24 Hours", StringComparison.OrdinalIgnoreCase) ||
                hours.Equals("Open 24/7", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (hours.Equals("Closed", StringComparison.OrdinalIgnoreCase))
                return false;

            return CheckTimeRanges(hours, currentTime);
        }

        private static bool CheckTimeRanges(string hours, DateTime currentTime)
        {
            var periods = hours.Split(',');
            foreach (var period in periods)
            {
                var trimmedPeriod = period.Trim();
                var times = trimmedPeriod.Split('-');

                if (times.Length != 2)
                    continue;

                if (DateTime.TryParse(times[0].Trim(), out DateTime openTime) &&
                    DateTime.TryParse(times[1].Trim(), out DateTime closeTime))
                {
                    openTime = currentTime.Date.Add(openTime.TimeOfDay);
                    closeTime = currentTime.Date.Add(closeTime.TimeOfDay);

                    if (closeTime < openTime)
                        closeTime = closeTime.AddDays(1);

                    if (currentTime >= openTime && currentTime <= closeTime)
                        return true;
                }
            }

            return false;
        }

        public static BusinessHours ParseHoursString(string hoursString)
        {
            return new BusinessHours(hoursString);
        }
    }
}
