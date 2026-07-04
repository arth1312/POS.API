using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: MenuItemsRequest
    // ==========================================
    public class MenuItemsRequest
    {
        public Guid PublicId { get; set; }
        public int? CategoryId { get; set; }
        public int? MenuId { get; set; }
        public string? ItemName { get; set; }
        public string? ItemDescription { get; set; }
        public string? ItemCode { get; set; }
        public decimal? Price { get; set; }
        public decimal? Stock { get; set; }
        public string? ProductImage { get; set; }
        public string? AvailabilityStatus { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: MenuItemsResponse
    // ==========================================
    public class MenuItemsResponse
    {
        public int? ItemId { get; set; }
        public Guid PublicId { get; set; }
        public int? CategoryId { get; set; }
        public int? MenuId { get; set; }
        public string? ItemName { get; set; }
        public string? ItemDescription { get; set; }
        public string? ItemCode { get; set; }
        public decimal? Price { get; set; }
        public decimal? Stock { get; set; }
        public string? ProductImage { get; set; }
        public string? AvailabilityStatus { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CategoryName { get; set; }
        public string? MenuName { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class MenuItemsInsertRequest
    {
        public MenuItemsRequest MenuItems { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

    public class MenuItemsUpdateRequest
    {
        public Guid PublicId { get; set; }
        public MenuItemsRequest MenuItems { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

}