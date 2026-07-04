using System;

namespace POS.Models
{
    public class TaxOverrideLog
    {
        public int OverrideId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public decimal OriginalTaxRate { get; set; }
        public decimal OverrideTaxRate { get; set; }
        public decimal OriginalTaxAmount { get; set; }
        public decimal OverrideTaxAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int ApprovedBy { get; set; }
        public DateTime ApprovalDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class TaxOverrideInsertRequest
    {
        public int OrderId { get; set; }
        public decimal OriginalTaxRate { get; set; }
        public decimal OverrideTaxRate { get; set; }
        public decimal OriginalTaxAmount { get; set; }
        public decimal OverrideTaxAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int ApprovedBy { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class VerifyManagerPinRequest
    {
        public string Pin { get; set; } = string.Empty;
    }

    // ==========================================
    // Response Model
    // ==========================================
    public class TaxOverrideLogResponse
    {
        public int OverrideId { get; set; }
        public Guid PublicId { get; set; }
        public int OrderId { get; set; }
        public decimal OriginalTaxRate { get; set; }
        public decimal OverrideTaxRate { get; set; }
        public decimal OriginalTaxAmount { get; set; }
        public decimal OverrideTaxAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public int ApprovedBy { get; set; }
        public string? ApprovedByName { get; set; }
        public DateTime ApprovalDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsDeleted { get; set; }
    }

    // ==========================================
    // Verify PIN Response
    // ==========================================
    public class VerifyPinResponse
    {
        public int StaffID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int RoleId { get; set; }
    }
}
