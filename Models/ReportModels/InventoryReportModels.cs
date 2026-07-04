namespace POS.Models
{
    // ==========================================
    // Report Models: Inventory
    // ==========================================

    public class InventoryCurrentStockResponse
    {
        public int? ProductID { get; set; }
        public string? ProductName { get; set; }
        public string? CategoryName { get; set; }
        public string? UnitName { get; set; }
        public decimal Quantity { get; set; }
        public string? StockStatus { get; set; }
        public decimal Price { get; set; }
        public decimal StockValue { get; set; }
    }

    public class InventoryLowStockResponse
    {
        public int? ProductID { get; set; }
        public string? ProductName { get; set; }
        public decimal Quantity { get; set; }
    }

    public class InventoryStockInResponse
    {
        public int TotalProducts { get; set; }
        public decimal TotalStockIn { get; set; }
    }

    public class InventoryStockOutResponse
    {
        public int OutOfStockProducts { get; set; }
    }

    public class InventoryWastageResponse
    {
        public int? ProductID { get; set; }
        public string? ProductName { get; set; }
        public decimal Quantity { get; set; }
        public string? ProductStatus { get; set; }
    }

    public class InventoryValuationResponse
    {
        public decimal TotalInventoryValue { get; set; }
    }

    public class InventoryReportResponse
    {
        public List<InventoryCurrentStockResponse>? CurrentStock { get; set; }
        public List<InventoryLowStockResponse>? LowStock { get; set; }
        public InventoryStockInResponse? StockIn { get; set; }
        public InventoryStockOutResponse? StockOut { get; set; }
        public List<InventoryWastageResponse>? WastageItems { get; set; }
        public InventoryValuationResponse? InventoryValuation { get; set; }
    }
}
