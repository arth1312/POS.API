using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using POS.Helpers;

namespace POS.Models
{
    // ==========================================
    // Request model: InventoryRequest
    // ==========================================
    public class InventoryRequest
    {
        public Guid PublicID { get; set; } = Guid.Empty;
        public int? MenuItemId { get; set; }
        public string? ProductName { get; set; }
        public int? CategoryId { get; set; }
        public int? UnitID { get; set; }
        public int? Quantity { get; set; }
        public string? StockStatus { get; set; }
        public string? ProductStatus { get; set; }
        public decimal? Price { get; set; }
        public bool? IsPerishable { get; set; }
        public string? ProductImage { get; set; }
        public string? Description { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string? ProductType { get; set; }
    }

    // ==========================================
    // Response model: InventoryResponse
    // ==========================================
    public class InventoryResponse
    {
        public int? ProductID { get; set; }
        public Guid PublicId { get; set; } // Changed to PublicId to match frontend conventions if needed
        public string? ProductName { get; set; }
        public int? CategoryId { get; set; }
        public int? UnitID { get; set; }
        public int? Quantity { get; set; }
        public string? StockStatus { get; set; }
        public string? ProductStatus { get; set; }
        public decimal? Price { get; set; }
        public bool? IsPerishable { get; set; }
        public string? ProductImage { get; set; }
        public string? Description { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
        public string? CategoryName { get; set; }
        public string? UnitName { get; set; }
        public int? MenuItemId { get; set; }
        public string? ItemName { get; set; }
        public string? ProductType { get; set; }
    }

    public class InventoryInsertRequest
    {
        public InventoryRequest Inventory { get; set; } = new();
        public string? ImagePath { get; set; }
        public List<FileItem>? FileItems { get; set; }
        public string? RecipeJson { get; set; }
    }

    public class InventoryUpdateRequest
    {
        public Guid PublicID { get; set; } = Guid.Empty;
        public InventoryRequest Inventory { get; set; } = new();
        public string? ImagePath { get; set; }
        public List<FileItem>? FileItems { get; set; }
        public string? RecipeJson { get; set; }
    }
}