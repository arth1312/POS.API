namespace POS.Models
{
    public class Roles
    {
        public int RoleID { get; set; }
        public Guid PublicId { get; set; }
        public string RoleName { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }

}