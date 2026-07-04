using System;
using System.Text.Json.Serialization;

namespace POS.ViewModel
{
    public class NotificationInsertRequest
    {
        [JsonPropertyName("user_id")]
        public long UserId { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;

        [JsonPropertyName("notification_type")]
        public string NotificationType { get; set; } = string.Empty;

        [JsonPropertyName("reference_id")]
        public long? ReferenceId { get; set; }

        [JsonPropertyName("reference_table")]
        public string ReferenceTable { get; set; } = string.Empty;

        [JsonPropertyName("created_by")]
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class UnreadNotificationCountDto
    {
        [JsonPropertyName("unread_count")]
        public int UnreadCount { get; set; }
    }

    public class SoftDeleteOldNotificationsRequest
    {
        [JsonPropertyName("days_old")]
        public int DaysOld { get; set; } = 30;
    }
}
