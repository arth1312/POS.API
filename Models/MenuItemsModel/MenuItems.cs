namespace POS.Models
{
    public class MenuItems
    {
        public int ItemId { get; set; }
        public Guid PublicId { get; set; }
        public int CategoryId { get; set; }
        public int MenuId { get; set; }
        public string ItemName { get; set; }
        public string ItemDescription { get; set; }
        public string ItemCode { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
        public string ProductImage { get; set; }
        public string AvailabilityStatus { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }

}