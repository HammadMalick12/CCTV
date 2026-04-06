using System.Security.Cryptography;

namespace Common
{
    public class Utility
    {

        public static string ConvertToLocalDateTime(DateTime utcDateTime)
        {
            if (utcDateTime == DateTime.MinValue) return "";

            // Convert UTC to local time
            DateTime localDateTime = utcDateTime.ToLocalTime();

            // Format as "DD/MM/YYYY hh:mm AM/PM"
            return localDateTime.ToString("dd/MM/yyyy hh:mm tt");
        }

        public static string FormatedDateTime(string dateStr, string timeStr)
        {
            DateTime date = DateTime.Parse(dateStr);
            string formattedTime = "";
            if (!string.IsNullOrEmpty(timeStr))
            {
                TimeSpan time = TimeSpan.Parse(timeStr);
                formattedTime = time.ToString(@"hh\:mm\:ss");
            }

            // Format the date and time
            string formattedDate = date.ToString("MM/dd/yyyy");
            if (string.IsNullOrEmpty(formattedTime))
            {
                formattedDate = date.ToString(@"MM/dd/yyyy hh\:mm\:ss");
            }


            // Combine the formatted date and time
            string formattedDateTime = $"{formattedDate} {formattedTime}";
            return formattedDateTime;
        }

        public static string GetEventDescription(string eventType)
        {
            if(string.IsNullOrEmpty(eventType))
            {
                return "Unknown event type.";
            }
            return eventType switch
            {
                "linedetection" => "Line has been crossed",
                "fielddetection" => "Intrusion has been detected",
                "alarmResult" => "An unauthorized person has been detected in the area",
                "VMD" => "Video Motion Detection",
                _ => "Unknown event type."
            };
        }

        public static string GetEventType(string eventType)
        {
            return eventType switch
            {
                "VMD" => "Motion",
                "alarmResult" => "Unauthorized Person",
                "linedetection" => "Line",
                "fielddetection" => "Intrusion",
                _ => "Unknown Event."
            };
        }

        public static string GenerateResetToken()
        {
            using (var rng = RandomNumberGenerator.Create())
            {
                var tokenBytes = new byte[32];
                rng.GetBytes(tokenBytes);
                return Convert.ToBase64String(tokenBytes);
            }
        }
    }
}
