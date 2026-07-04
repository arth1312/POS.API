namespace POS.Models
{
    // ==========================================
    // Report Models: Dashboard
    // ==========================================

    public class DashboardKpiResponse
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalTax { get; set; }
        public decimal Profit { get; set; }
    }

    public class DashboardTopItemResponse
    {
        public string? ItemName { get; set; }
        public int TotalQty { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class DashboardDailySalesResponse
    {
        public DateTime? SalesDate { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class DashboardOrderStatusResponse
    {
        public string? Status { get; set; }
        public int TotalCount { get; set; }
    }

    public class DashboardPaymentStatusResponse
    {
        public string? PaymentStatus { get; set; }
        public int TotalCount { get; set; }
    }

    public class DashboardReportResponse
    {
        public DashboardKpiResponse? KpiCards { get; set; }
        public List<DashboardTopItemResponse>? TopSellingItems { get; set; }
        public List<DashboardDailySalesResponse>? DailySalesChart { get; set; }
        public List<DashboardOrderStatusResponse>? OrderStatusSummary { get; set; }
        public List<DashboardPaymentStatusResponse>? PaymentStatusSummary { get; set; }
    }

    public class ReportDateRangeRequest
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
