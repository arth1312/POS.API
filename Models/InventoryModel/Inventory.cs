namespace POS.Models
{
    public class Inventory
    {
        public int ProductID { get; set; }
        public Guid PublicID { get; set; }
        public int? MenuItemId { get; set; }
        public string ProductName { get; set; }
        public int CategoryId { get; set; }
        public int UnitID { get; set; }
        public int Quantity { get; set; }
        public string StockStatus { get; set; }
        public string ProductStatus { get; set; }
        public decimal Price { get; set; }
        public bool IsPerishable { get; set; }
        public string ProductImage { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public bool IsDeleted { get; set; }
    }

}