using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: TableMasterRequest
    // ==========================================
    public class TableMasterRequest
    {
         public Guid PublicId { get; set; }
         public int? FloorId { get; set; }
         public string? TableNumber { get; set; }
         public int? Capacity { get; set; }
         public string? Status { get; set; }
         public string? QRCodeUrl { get; set; }
         public DateTime? CreatedAt { get; set; }
         public string? CreatedBy { get; set; }
         public DateTime? UpdatedAt { get; set; }
         public string? UpdatedBy { get; set; }
         public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: TableMasterResponse
    // ==========================================
    public class TableMasterResponse
    {
         public int? TableId { get; set; }
         public Guid PublicId { get; set; }
         public int? FloorId { get; set; }
         public string? TableNumber { get; set; }
         public int? Capacity { get; set; }
         public string? Status { get; set; }
         public string? QRCodeUrl { get; set; }
         public DateTime? CreatedAt { get; set; }
         public string? CreatedBy { get; set; }
         public DateTime? UpdatedAt { get; set; }
         public string? UpdatedBy { get; set; }
         public bool? IsDeleted { get; set; }
    }

    public class TableMasterInsertRequest
    {
        public TableMasterRequest TableMaster { get; set; } = new();
    }

    public class TableMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public TableMasterRequest TableMaster { get; set; } = new();
    }

}