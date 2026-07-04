using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: CategoryRequest
    // ==========================================
    public class CategoryRequest
    {
        public Guid PublicId { get; set; }
        public string? CategoryName { get; set; } = string.Empty;
        public string? CategoryIcon { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? CreatedBy { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: CategoryResponse
    // ==========================================
    public class CategoryResponse
    {
        public int? CategoryId { get; set; }
        public Guid PublicId { get; set; }
        public string? CategoryName { get; set; } = string.Empty;
        public string? CategoryIcon { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? CreatedBy { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; } = string.Empty;
        public DateTime? UpdatedDate { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class CategoryInsertRequest
    {
        public CategoryRequest Category { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

    public class CategoryUpdateRequest
    {
        public Guid PublicId { get; set; }
        public CategoryRequest Category { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

}