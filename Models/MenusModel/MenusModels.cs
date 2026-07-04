using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: MenusRequest
    // ==========================================
    public class MenusRequest
    {
        public Guid PublicId { get; set; }
        public string MenuName { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: MenusResponse
    // ==========================================
    public class MenusResponse
    {
        public int? MenuId { get; set; }
        public Guid PublicId { get; set; }
        public string MenuName { get; set; }
        public string Description { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class MenusInsertRequest
    {
        public MenusRequest Menus { get; set; } = new();
    }

    public class MenusUpdateRequest
    {
        public Guid PublicId { get; set; }
        public MenusRequest Menus { get; set; } = new();
    }

}