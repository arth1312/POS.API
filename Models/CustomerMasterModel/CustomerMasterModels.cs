using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: CustomerMasterRequest
    // ==========================================
    public class CustomerMasterRequest
    {
        public Guid PublicId { get; set; }
        public string? Title { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: CustomerMasterResponse
    // ==========================================
    public class CustomerMasterResponse
    {
        public int? CustomerId { get; set; }
        public Guid PublicId { get; set; }
        public string? Title { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class CustomerMasterInsertRequest
    {
        public CustomerMasterRequest CustomerMaster { get; set; } = new();
    }

    public class CustomerMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public CustomerMasterRequest CustomerMaster { get; set; } = new();
    }

}