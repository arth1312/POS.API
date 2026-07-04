using System;

namespace POS.Models
{
    public class ComboDetail
    {
        public int ComboDetailId { get; set; }
        public Guid PublicId { get; set; }
        public int ComboId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
