using System;

namespace POS.Models
{
    public class OrderRefund
    {
        public int RefundId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public decimal RefundAmount { get; set; }
        public int RefundMethodId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }

    public class OrderRefundInsertRequest
    {
        public int OrderId { get; set; }
        public decimal RefundAmount { get; set; }
        public int RefundMethodId { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class OrderRefundListRequest
    {
        public string? SearchText { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class OrderRefundResponse
    {
        public int RefundId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal OrderTotal { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public decimal RefundAmount { get; set; }
        public int RefundMethodId { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class OrderRefundListResponse
    {
        public int TotalRecords { get; set; }
        public int RefundId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public decimal OrderTotal { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public decimal RefundAmount { get; set; }
        public int RefundMethodId { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        public string ApprovedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
