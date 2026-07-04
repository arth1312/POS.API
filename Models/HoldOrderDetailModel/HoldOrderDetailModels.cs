using System;

namespace POS.Models
{
    // ==========================================
    // Request model: HoldOrderDetailRequest
    // ==========================================
    public class HoldOrderDetailRequest
    {
        public Guid PublicId { get; set; }
        public int? HoldOrderId { get; set; }
        public int? ItemId { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? SpecialInstruction { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: HoldOrderDetailResponse
    // ==========================================
    public class HoldOrderDetailResponse
    {
        public int? HoldOrderDetailId { get; set; }
        public Guid PublicId { get; set; }
        public int? HoldOrderId { get; set; }
        public int? ItemId { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? SpecialInstruction { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class HoldOrderDetailInsertRequest
    {
        public HoldOrderDetailRequest HoldOrderDetail { get; set; } = new();
    }

    public class HoldOrderDetailUpdateRequest
    {
        public Guid PublicId { get; set; }
        public HoldOrderDetailRequest HoldOrderDetail { get; set; } = new();
    }
}
