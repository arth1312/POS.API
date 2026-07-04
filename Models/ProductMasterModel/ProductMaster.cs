namespace POS.Models
{
    public class ProductMaster
    {
        public int ProductId { get; set; }
        public Guid PublicId { get; set; }
        public int CategoryId { get; set; }
        public int MenuId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public string ProductCode { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
        public string ProductImage { get; set; }
        public string AvailabilityStatus { get; set; }
        public string ProductType { get; set; }
        public bool IsMenu { get; set; }
        public bool IsPerishable { get; set; }
        public int? UnitId { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}