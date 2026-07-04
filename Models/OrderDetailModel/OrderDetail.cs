namespace POS.Models
{
    public class OrderDetail
    {
        public int OrderDetailId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public int? ItemId { get; set; }
        public int? ComboId { get; set; }
        public Guid? OrderComboGuid { get; set; }
        public bool IsComboParent { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal TotalAmount { get; set; }
        public string KitchenStatus { get; set; }
        public string SpecialInstruction { get; set; }
        public string? ImageType { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

}