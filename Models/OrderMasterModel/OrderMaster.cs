namespace POS.Models
{
    public class OrderMaster
    {
        public int OrderId { get; set; }
        public Guid PublicId { get; set; }
        public int TableId { get; set; }
        public int CustomerId { get; set; }
        public int StaffId { get; set; }
        public string OrderNumber { get; set; }
        public decimal SubTotal { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TipAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; }
        public string Status { get; set; }
        public string CustomerNote { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

}