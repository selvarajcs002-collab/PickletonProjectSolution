using System;

namespace PickleonProjectSolution.Utility
{
    public static class TimeHelper
    {
        public static string GetTimeAgo(DateTime dateTime)
        {
            TimeSpan timeSpan = DateTime.Now.Subtract(dateTime);

            if (timeSpan <= TimeSpan.FromSeconds(60))
            {
                return $"{timeSpan.Seconds}s ago";
            }
            if (timeSpan <= TimeSpan.FromMinutes(60))
            {
                return timeSpan.Minutes > 1 ? $"{timeSpan.Minutes}m ago" : "1m ago";
            }
            if (timeSpan <= TimeSpan.FromHours(24))
            {
                return timeSpan.Hours > 1 ? $"{timeSpan.Hours}h ago" : "1h ago";
            }
            if (timeSpan <= TimeSpan.FromDays(30))
            {
                return timeSpan.Days > 1 ? $"{timeSpan.Days}d ago" : "1d ago";
            }
            if (timeSpan <= TimeSpan.FromDays(365))
            {
                return timeSpan.Days > 30 ? $"{timeSpan.Days / 30}mo ago" : "1mo ago";
            }
            return timeSpan.Days > 365 ? $"{timeSpan.Days / 365}y ago" : "1y ago";
        }
    }
}
