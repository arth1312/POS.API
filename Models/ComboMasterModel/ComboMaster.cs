using System;

namespace POS.Models
{
    public class ComboMaster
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
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
