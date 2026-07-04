using System;
using System.Text.Json.Serialization;

namespace POS.ViewModel
{
    public class UserInsertRequest
    {
        [JsonPropertyName("full_name")]
        public string FullName { get; set; } = string.Empty;

        [JsonPropertyName("email")]
        public string Email { get; set; } = string.Empty;

        [JsonPropertyName("phone_number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [JsonPropertyName("profile_image")]
        public string ProfileImage { get; set; } = string.Empty;

        [JsonPropertyName("role_name")]
        public string RoleName { get; set; } = string.Empty;

        [JsonPropertyName("address")]
        public string Address { get; set; } = string.Empty;

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; }
    }

    public class UserUpdateRequest : UserInsertRequest
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }
    }

    public class UserAccessUpdateRequest
    {
        [JsonPropertyName("user_id")]
        public long UserId { get; set; }

        [JsonPropertyName("can_dashboard")]
        public bool CanDashboard { get; set; }

        [JsonPropertyName("can_reports")]
        public bool CanReports { get; set; }

        [JsonPropertyName("can_inventory")]
        public bool CanInventory { get; set; }

        [JsonPropertyName("can_orders")]
        public bool CanOrders { get; set; }

        [JsonPropertyName("can_customers")]
        public bool CanCustomers { get; set; }

        [JsonPropertyName("can_settings")]
        public bool CanSettings { get; set; }
    }
}
