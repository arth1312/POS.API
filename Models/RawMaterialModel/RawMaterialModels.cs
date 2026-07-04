using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: RawMaterialRequest
    // ==========================================
    public class RawMaterialRequest
    {
        public Guid PublicId { get; set; }
        public int CategoryId { get; set; }
        public int MenuId { get; set; }
        public string? RawMaterialName { get; set; }
        public string? RawMaterialDescription { get; set; }
        public string? RawMaterialCode { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
        public string? ProductImage { get; set; }
        public bool IsMenu { get; set; }
        public string? AvailabilityStatus { get; set; }
        public int? FinishProductId { get; set; }
        public int? UnitId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: RawMaterialResponse
    // ==========================================
    public class RawMaterialResponse
    {
        public int RawMaterialId { get; set; }
        public Guid PublicId { get; set; }
        public int CategoryId { get; set; }
        public int MenuId { get; set; }
        public string? RawMaterialName { get; set; }
        public string? RawMaterialDescription { get; set; }
        public string? RawMaterialCode { get; set; }
        public decimal Price { get; set; }
        public decimal Stock { get; set; }
        public string? ProductImage { get; set; }
        public bool IsMenu { get; set; }
        public string? AvailabilityStatus { get; set; }
        public int? FinishProductId { get; set; }
        public int? UnitId { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? CategoryName { get; set; }
        public string? MenuName { get; set; }
        public string? FinishProductName { get; set; }
    }

    // ==========================================
    // Insert Request model: RawMaterialInsertRequest
    // ==========================================
    public class RawMaterialInsertRequest
    {
        public RawMaterialRequest RawMaterial { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

    // ==========================================
    // Update Request model: RawMaterialUpdateRequest
    // ==========================================
    public class RawMaterialUpdateRequest
    {
        public Guid PublicId { get; set; }
        public RawMaterialRequest RawMaterial { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }
}