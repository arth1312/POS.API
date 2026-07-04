using System;
using System.Collections.Generic;

namespace POS.Models
{
    // ==========================================
    // Request/Response models: ComboDetail
    // ==========================================
    public class ComboDetailRequest
    {
        public Guid PublicId { get; set; }
        public int ComboId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; } = 1;
        public string? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class ComboDetailResponse
    {
        public int ComboDetailId { get; set; }
        public Guid PublicId { get; set; }
        public int ComboId { get; set; }
        public string? ComboName { get; set; }
        public int ItemId { get; set; }
        public string? ItemName { get; set; }
        public int Quantity { get; set; }
        public bool IsDeleted { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? TotalCount { get; set; }
    }

    public class ComboDetailInsertRequest
    {
        public ComboDetailRequest ComboDetail { get; set; } = new();
    }

    public class ComboDetailUpdateRequest
    {
        public Guid PublicId { get; set; }
        public ComboDetailRequest ComboDetail { get; set; } = new();
    }
}
