using System;

namespace POS.Models
{
    public class AppUser
    {
        public long Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class UserAccess
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty; // Used in USP_Get_All_User_Access
        public bool CanDashboard { get; set; }
        public bool CanReports { get; set; }
        public bool CanInventory { get; set; }
        public bool CanOrders { get; set; }
        public bool CanCustomers { get; set; }
        public bool CanSettings { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
