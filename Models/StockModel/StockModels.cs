using System;

namespace POS.Models
{
    public class UpdateStockRequest
    {
        public int? ProductID { get; set; }
        public int? RawMaterialID { get; set; }
        public decimal Quantity { get; set; }
        public string TransactionType { get; set; }
    }

    public class ProductionRequest
    {
        public int FinishProductId { get; set; }
        public decimal Quantity { get; set; }
        public string CreatedBy { get; set; } = "System";
    }
}
