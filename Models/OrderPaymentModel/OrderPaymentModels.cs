using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: OrderPaymentRequest
    // ==========================================
    public class OrderPaymentRequest
    {
        public Guid PublicId { get; set; }
        public int? OrderId { get; set; }
        public int? PaymentMethodId { get; set; }
        public int? PaymentSequence { get; set; }
        public string? CardHolderName { get; set; }
        public string? CardNumber { get; set; }
        public decimal? AmountReceived { get; set; }
        public decimal? ChangeReturned { get; set; }
        public string? TransactionStatus { get; set; }
        public string? TransactionNumber { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: OrderPaymentResponse
    // ==========================================
    public class OrderPaymentResponse
    {
        public int? OrderPaymentId { get; set; }
        public Guid PublicId { get; set; }
        public int? OrderId { get; set; }
        public int? PaymentMethodId { get; set; }
        public int? PaymentSequence { get; set; }
        public string? CardHolderName { get; set; }
        public string? CardNumber { get; set; }
        public decimal? AmountReceived { get; set; }
        public decimal? ChangeReturned { get; set; }
        public string? TransactionStatus { get; set; }
        public string? TransactionNumber { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class OrderPaymentInsertRequest
    {
        public OrderPaymentRequest OrderPayment { get; set; } = new();
    }

    public class OrderPaymentUpdateRequest
    {
        public Guid PublicId { get; set; }
        public OrderPaymentRequest OrderPayment { get; set; } = new();
    }

    public class ProcessPaymentRequest
    {
        public int OrderId { get; set; }
        public int PaymentMethodId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionStatus { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    }

}