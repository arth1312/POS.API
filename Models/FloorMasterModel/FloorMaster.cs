namespace POS.Models
{
    public class FloorMaster
    {
        public int FloorId { get; set; }
        public Guid PublicId { get; set; }
        public string FloorName { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

}