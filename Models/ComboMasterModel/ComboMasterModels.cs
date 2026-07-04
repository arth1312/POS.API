using System;
using System.Collections.Generic;

namespace POS.Models
{
    // ==========================================
    // Request/Response models: ComboMaster
    // ==========================================
    public class ComboMasterRequest
    {
        public Guid PublicId { get; set; }
        public string ComboName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal FinalPrice { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string? ProductImage { get; set; }
        public bool IsActive { get; set; } = true;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class ComboMasterResponse
    {
        public int ComboId { get; set; }
        public Guid PublicId { get; set; }
        public string ComboName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal FinalPrice { get; set; }
        public decimal? OriginalPrice { get; set; }
        public decimal? DiscountAmount { get; set; }
        public string? ProductImage { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? TotalCount { get; set; }
    }

    public class ComboMasterInsertRequest
    {
        public ComboMasterRequest ComboMaster { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

    public class ComboMasterUpdateRequest
    {
        public Guid PublicId { get; set; }
        public ComboMasterRequest ComboMaster { get; set; } = new();
        public List<FileItem>? FileItems { get; set; }
    }

    public class ComboStockUpdateRequest
    {
        public int ComboId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
