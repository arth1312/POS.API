namespace POS.Models
{
    public class Menus
    {
        public int MenuId { get; set; }
        public Guid PublicId { get; set; }
        public string MenuName { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }

}