using System;

namespace POS.Models
{
    // ==========================================
    // Request model: HoldOrderRequest
    // ==========================================
    public class HoldOrderRequest
    {
        public Guid PublicId { get; set; }
        public int? TableId { get; set; }
        public int? CustomerId { get; set; }
        public int? StaffId { get; set; }
        public string? HoldReferenceNumber { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? Status { get; set; }
        public string? CustomerNote { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: HoldOrderResponse
    // ==========================================
    public class HoldOrderResponse
    {
        public int? HoldOrderId { get; set; }
        public Guid PublicId { get; set; }
        public int? TableId { get; set; }
        public int? CustomerId { get; set; }
        public int? StaffId { get; set; }
        public string? HoldReferenceNumber { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? Status { get; set; }
        public string? CustomerNote { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class HoldOrderInsertRequest
    {
        public HoldOrderRequest HoldOrder { get; set; } = new();
    }

    public class HoldOrderUpdateRequest
    {
        public Guid PublicId { get; set; }
        public HoldOrderRequest HoldOrder { get; set; } = new();
    }
}
