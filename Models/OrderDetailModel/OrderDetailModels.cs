using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory

namespace POS.Models
{
    // ==========================================
    // Request model: OrderDetailRequest
    // ==========================================
    public class OrderDetailRequest
    {
        public Guid PublicId { get; set; }
        public int? OrderId { get; set; }
        public int? ItemId { get; set; }
        public int? ComboId { get; set; }
        public Guid? OrderComboGuid { get; set; }
        public bool IsComboParent { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? KitchenStatus { get; set; }
        public string? SpecialInstruction { get; set; }
        public string? ImageType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    // ==========================================
    // Response model: OrderDetailResponse
    // ==========================================
    public class OrderDetailResponse
    {
        public int? OrderDetailId { get; set; }
        public Guid PublicId { get; set; }
        public int? OrderId { get; set; }
        public int? ItemId { get; set; }
        public int? ComboId { get; set; }
        public Guid? OrderComboGuid { get; set; }
        public bool IsComboParent { get; set; }
        public int? Quantity { get; set; }
        public decimal? Price { get; set; }
        public decimal? TotalAmount { get; set; }
        public string? KitchenStatus { get; set; }
        public string? SpecialInstruction { get; set; }
        public string? ImageType { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class OrderDetailInsertRequest
    {
        public OrderDetailRequest OrderDetail { get; set; } = new();
    }

    public class OrderDetailUpdateRequest
    {
        public Guid PublicId { get; set; }
        public OrderDetailRequest OrderDetail { get; set; } = new();
    }

    public class UpdateKitchenStatusRequest
    {
        public Guid PublicId { get; set; }
        public string KitchenStatus { get; set; }
        public string UpdatedBy { get; set; }
    }

}