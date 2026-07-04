using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: StaffRequest
    // ==========================================
    public class StaffRequest
    {
        public Guid PublicId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int? RoleID { get; set; }
        public decimal? Salary { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; }
        public string ShiftStartTime { get; set; }
        public string ShiftEndTime { get; set; }
        public string ProfileImage { get; set; }
        public string AdditionalDetails { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeleted { get; set; }
        public string? PIN { get; set; }
    }

    // ==========================================
    // Response model: StaffResponse
    // ==========================================
    public class StaffResponse
    {
        public int? StaffID { get; set; }
        public Guid PublicId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int? RoleID { get; set; }
        public string RoleName { get; set; }
        public decimal? Salary { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Address { get; set; }
        public string ShiftStartTime { get; set; }
        public string ShiftEndTime { get; set; }
        public string ProfileImage { get; set; }
        public string AdditionalDetails { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeleted { get; set; }
        public string? PIN { get; set; }

        public List<RolesDropdown> RolesList { get; set; } = new();
    }

    public class RolesDropdown
    {
        public int? RoleID { get; set; }
        public string RoleName { get; set; }
    }

    public class StaffInsertRequest
    {
        public StaffRequest Staff { get; set; } = new();

        public string? ImagePath { get; set; }
        public List<StaffFileItem>? FileItems { get; set; }
    }

    public class StaffUpdateRequest
    {
        public Guid PublicId { get; set; }
        public StaffRequest Staff { get; set; } = new();

        public string? ImagePath { get; set; }
        public List<StaffFileItem>? FileItems { get; set; }
    }

    public class StaffFileItem
    {
        public string FileName { get; set; } = "";
        public string FileUrl { get; set; } = "";
        public long FileSizeBytes { get; set; }
        public string MimeType { get; set; } = "";
        public int SortOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

}