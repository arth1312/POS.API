using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: FloorMasterRequest
    // ==========================================
    public class FloorMasterRequest
    {
        public Guid PublicId { get; set; }
        public string? FloorName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: FloorMasterResponse
    // ==========================================
    public class FloorMasterResponse
    {
        public int? FloorId { get; set; }
        public Guid PublicId { get; set; }
        public string? FloorName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class FloorMasterInsertRequest
    {
        public FloorMasterRequest FloorMaster { get; set; } = new();
    }

    public class FloorMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public FloorMasterRequest FloorMaster { get; set; } = new();
    }

}