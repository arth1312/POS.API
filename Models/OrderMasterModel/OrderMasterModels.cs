using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: OrderMasterRequest
    // ==========================================
    public class OrderMasterRequest
    {
        public Guid PublicId { get; set; }
        public int? TableId { get; set; }
        public int? CustomerId { get; set; }
        public int? StaffId { get; set; }
        public string? OrderNumber { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TipAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? PaymentStatus { get; set; }
        public string? Status { get; set; }
        public string? CustomerNote { get; set; }
        public string? OrderType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
        public string? TrackingNumber { get; set; }
        public DateTime? EstimatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }

    // ==========================================
    // Response model: OrderMasterResponse
    // ==========================================
    public class OrderMasterResponse
    {
        public int? OrderId { get; set; }
        public Guid PublicId { get; set; }
        public int? TableId { get; set; }
        public int? CustomerId { get; set; }
        public int? StaffId { get; set; }
        public string? OrderNumber { get; set; }
        public decimal? SubTotal { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? DiscountAmount { get; set; }
        public decimal? TipAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? PaymentStatus { get; set; }
        public string? Status { get; set; }
        public string? CustomerNote { get; set; }
        public string? OrderType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
        public string? TrackingNumber { get; set; }
        public DateTime? EstimatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }

    public class OrderMasterInsertRequest
    {
        public OrderMasterRequest OrderMaster { get; set; } = new();
    }

    public class OrderMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public OrderMasterRequest OrderMaster { get; set; } = new();
    }

    public class UpdateDeliveryStatusRequest
    {
        public Guid PublicId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
    }

    public class OrderTrackerResponse
    {
        public int OrderId { get; set; }
        public Guid OrderPublicId { get; set; }
        public string OrderNumber { get; set; }
        public int? CustomerId { get; set; }
        public string Status { get; set; }
        public string PaymentStatus { get; set; }
        public string CustomerName { get; set; }
        public bool IsFeedbackSubmitted { get; set; }
        public string? TrackingNumber { get; set; }
        public string? OrderType { get; set; }
        public DateTime? EstimatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }

}