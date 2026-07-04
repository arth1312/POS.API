using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: PaymentMasterRequest
    // ==========================================
    public class PaymentMasterRequest
    {
        public Guid PublicId { get; set; }
        public int? ReservationId { get; set; }
        public int? PaymentMethodId { get; set; }
        public string? CardHolderName { get; set; }
        public string? CardNumber { get; set; }
        public decimal? PaymentAmount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: PaymentMasterResponse
    // ==========================================
    public class PaymentMasterResponse
    {
        public int? PaymentId { get; set; }
        public Guid PublicId { get; set; }
        public int? ReservationId { get; set; }
        public int? PaymentMethodId { get; set; }
        public string? CardHolderName { get; set; }
        public string? CardNumber { get; set; }
        public decimal? PaymentAmount { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class PaymentMasterInsertRequest
    {
        public PaymentMasterRequest PaymentMaster { get; set; } = new();
    }

    public class PaymentMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public PaymentMasterRequest PaymentMaster { get; set; } = new();
    }

}