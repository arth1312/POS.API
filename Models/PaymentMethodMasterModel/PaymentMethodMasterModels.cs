using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: PaymentMethodMasterRequest
    // ==========================================
    public class PaymentMethodMasterRequest
    {
        public Guid PublicId { get; set; }
        public string? PaymentMethodName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: PaymentMethodMasterResponse
    // ==========================================
    public class PaymentMethodMasterResponse
    {
        public int? PaymentMethodId { get; set; }
        public Guid PublicId { get; set; }
        public string? PaymentMethodName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class PaymentMethodMasterInsertRequest
    {
        public PaymentMethodMasterRequest PaymentMethodMaster { get; set; } = new();
    }

    public class PaymentMethodMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public PaymentMethodMasterRequest PaymentMethodMaster { get; set; } = new();
    }

}