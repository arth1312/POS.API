namespace POS.Models
{
    public class Attendance
    {
        public int AttendanceID { get; set; }
        public Guid PublicId { get; set; }
        public int StaffID { get; set; }
        public DateTime LogDate { get; set; }
        public string AttendanceStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }

}