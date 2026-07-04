namespace POS.Models
{
    public class RawMaterial
    {
        public int RawMaterialId { get; set; }
        public Guid PublicId { get; set; }
        public int CategoryId { get; set; }
        public int MenuId { get; set; }
        public string RawMaterialName { get; set; }
        public string RawMaterialDescription { get; set; }
        public string RawMaterialCode { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
        public string ProductImage { get; set; }
        public bool IsMenu { get; set; }
        public string AvailabilityStatus { get; set; }
        public int? FinishProductId { get; set; }
        public int? UnitId { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }
}