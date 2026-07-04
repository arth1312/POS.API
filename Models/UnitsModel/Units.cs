namespace POS.Models
{
    public class Units
    {
        public int UnitID { get; set; }
        public Guid PublicID { get; set; }
        public string UnitName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }

}