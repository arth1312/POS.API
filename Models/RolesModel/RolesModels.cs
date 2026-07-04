using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: RolesRequest
    // ==========================================
    public class RolesRequest
    {
        public Guid PublicId { get; set; }
        public string RoleName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: RolesResponse
    // ==========================================
    public class RolesResponse
    {
        public int? RoleID { get; set; }
        public Guid PublicId { get; set; }
        public string RoleName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class RolesInsertRequest
    {
        public RolesRequest Roles { get; set; } = new();
    }

    public class RolesUpdateRequest
    {
        public Guid PublicId { get; set; }
        public RolesRequest Roles { get; set; } = new();
    }

}