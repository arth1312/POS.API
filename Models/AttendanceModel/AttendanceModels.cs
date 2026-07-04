using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: AttendanceRequest
    // ==========================================
    public class AttendanceRequest
    {
        public Guid PublicId { get; set; }
        public int? StaffID { get; set; }
        public DateTime? LogDate { get; set; }
        public string AttendanceStatus { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: AttendanceResponse
    // ==========================================
    public class AttendanceResponse
    {
        public int? AttendanceID { get; set; }
        public Guid PublicId { get; set; }
        public int? StaffID { get; set; }
        public DateTime? LogDate { get; set; }
        public string AttendanceStatus { get; set; }
        public string StaffName { get; set; }
        public string RoleName { get; set; }
        public string ProfileImage { get; set; }
        public string ShiftStartTime { get; set; }
        public string ShiftEndTime { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeleted { get; set; }
        public int TotalCount { get; set; }
    }

    public class AttendanceInsertRequest
    {
        public AttendanceRequest Attendance { get; set; } = new();
    }

    public class AttendanceUpdateRequest
    {
        public Guid PublicId { get; set; }
        public AttendanceRequest Attendance { get; set; } = new();
    }

}