using System;

namespace POS.Models
{
    public class WasteManagementRequest
    {
        public int? WasteId { get; set; }
        public int? ProductID { get; set; }
        public int? ItemId { get; set; }
        public int WasteQuantity { get; set; }
        public string WasteReason { get; set; }
        public string? Notes { get; set; }
        public string CreatedBy { get; set; }
    }

    public class WasteManagementResponse
    {
        public int? WasteId { get; set; }
        public Guid? PublicId { get; set; }
        public string? ProductName { get; set; }
        public string? ItemName { get; set; }
        public int? WasteQuantity { get; set; }
        public string? WasteReason { get; set; }
        public DateTime? WasteDate { get; set; }
        public string? CreatedBy { get; set; }
    }
}
