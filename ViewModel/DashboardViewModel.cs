namespace POS.ViewModel
{
    // ==========================================
    // Dashboard ViewModels
    // ==========================================

    public class DashboardSummaryViewModel
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class DashboardPopularDishesViewModel
    {
        public int TopCount { get; set; } = 10;
    }

    public class DashboardOverviewChartViewModel
    {
        // Daily / Weekly / Monthly
        public string ViewType { get; set; } = "Monthly";
    }

    public class DashboardInventoryAlertViewModel
    {
        public int LowStockLimit { get; set; } = 10;
    }
}
