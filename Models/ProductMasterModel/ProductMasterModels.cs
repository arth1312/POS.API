using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: ProductMasterRequest
    // ==========================================
    public class ProductMasterRequest
    {
        public Guid PublicId { get; set; }
        public int? CategoryId { get; set; }
        public int? MenuId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public string? ProductCode { get; set; }
        public decimal? Price { get; set; }
        public decimal? Stock { get; set; }
        public string? ProductImage { get; set; }
        public string? AvailabilityStatus { get; set; }
        public string? ProductType { get; set; }
        public bool? IsMenu { get; set; }
        public bool? IsPerishable { get; set; }
        public int? UnitId { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: ProductMasterResponse
    // ==========================================
    public class ProductMasterResponse
    {
        public int? ProductId { get; set; }
        public Guid PublicId { get; set; }
        public int? CategoryId { get; set; }
        public int? MenuId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public string? ProductCode { get; set; }
        public decimal? Price { get; set; }
        public decimal? Stock { get; set; }
        public string? ProductImage { get; set; }
        public string? AvailabilityStatus { get; set; }
        public string? ProductType { get; set; }
        public bool? IsMenu { get; set; }
        public bool? IsPerishable { get; set; }
        public int? UnitId { get; set; }
        public bool? IsActive { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CategoryName { get; set; }
        public string? MenuName { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Insert Request model: ProductMasterInsertRequest
    // ==========================================
    public class ProductMasterInsertRequest
    {
        public ProductMasterRequest ProductMaster { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

    // ==========================================
    // Update Request model: ProductMasterUpdateRequest
    // ==========================================
    public class ProductMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public ProductMasterRequest ProductMaster { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }
}