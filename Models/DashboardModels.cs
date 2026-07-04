namespace POS.Models
{
    // ==========================================
    // Dashboard Models
    // ==========================================

    // 1. Summary
    public class DashboardSummaryResponse
    {
        public decimal DailySales { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public int TableOccupancy { get; set; }
        public int TotalTables { get; set; }
        public int ReservedTables { get; set; }
        public int TotalOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalMenuItems { get; set; }
        public int TotalStaff { get; set; }
    }

    // 2. Popular Dishes
    public class DashboardPopularDishResponse
    {
        public int ItemId { get; set; }
        public string? ItemName { get; set; }
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string? StockStatus { get; set; }
        public int TotalQuantitySold { get; set; }
        public decimal RevenuePerItem { get; set; }
    }

    // 3. Overview Chart
    public class DashboardOverviewChartResponse
    {
        public DateTime? ChartDate { get; set; }
        public int? WeekNo { get; set; }
        public string? MonthName { get; set; }
        public int? MonthNo { get; set; }
        public int TotalOrders { get; set; }
        public decimal Revenue { get; set; }
    }

    // 4. Table Status
    public class DashboardTableDetailResponse
    {
        public int TableId { get; set; }
        public string? TableNumber { get; set; }
        public string? FloorName { get; set; }
        public int Capacity { get; set; }
        public string? Status { get; set; }
    }

    public class DashboardTableStatusResponse
    {
        public int OccupiedTables { get; set; }
        public int AvailableTables { get; set; }
        public int ReservedTables { get; set; }
        public List<DashboardTableDetailResponse>? TableDetails { get; set; }
    }

    // 5. Inventory Alerts
    public class DashboardInventoryItemResponse
    {
        public int ProductID { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? StockStatus { get; set; }
    }

    public class DashboardInventorySummaryResponse
    {
        public int OutOfStockItems { get; set; }
        public int LowStockItems { get; set; }
        public int TotalInventoryItems { get; set; }
    }

    public class DashboardInventoryAlertResponse
    {
        public List<DashboardInventoryItemResponse>? OutOfStockItems { get; set; }
        public List<DashboardInventoryItemResponse>? LowStockItems { get; set; }
        public DashboardInventorySummaryResponse? AlertSummary { get; set; }
    }

    // 6. Export Overview
    public class DashboardOverviewExportResponse
    {
        public DateTime? Period { get; set; }
        public int? Year { get; set; }
        public int? WeekNo { get; set; }
        public string? Month { get; set; }
        public int? MonthNumber { get; set; }
        public int Sales { get; set; }
        public decimal Revenue { get; set; }
    }
}
