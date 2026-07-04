using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: UnitsRequest
    // ==========================================
    public class UnitsRequest
    {
        public Guid PublicID { get; set; }
        public string UnitName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: UnitsResponse
    // ==========================================
    public class UnitsResponse
    {
        public int? UnitID { get; set; }
        public Guid PublicID { get; set; }
        public string UnitName { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class UnitsInsertRequest
    {
        public UnitsRequest Units { get; set; } = new();
    }

    public class UnitsUpdateRequest
    {
        public Guid PublicID { get; set; }
        public UnitsRequest Units { get; set; } = new();
    }

}