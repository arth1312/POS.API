namespace POS.Models
{
    // ==========================================
    // Report Models: Staff
    // ==========================================

    public class StaffCashierPerformanceResponse
    {
        public string? CashierName { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalCollection { get; set; }
    }

    public class StaffWaiterPerformanceResponse
    {
        public string? WaiterName { get; set; }
        public int ServedOrders { get; set; }
        public decimal SalesAmount { get; set; }
    }

    public class StaffSalesResponse
    {
        public string? FullName { get; set; }
        public int OrdersHandled { get; set; }
        public decimal TotalSales { get; set; }
    }

    public class StaffShiftSummaryResponse
    {
        public string? ShiftStartTime { get; set; }
        public string? ShiftEndTime { get; set; }
        public int TotalStaff { get; set; }
    }

    public class StaffAttendanceSummaryResponse
    {
        public string? FullName { get; set; }
        public string? AttendanceStatus { get; set; }
        public int TotalDays { get; set; }
    }

    public class StaffReportResponse
    {
        public List<StaffCashierPerformanceResponse>? CashierPerformance { get; set; }
        public List<StaffWaiterPerformanceResponse>? WaiterPerformance { get; set; }
        public List<StaffSalesResponse>? StaffSales { get; set; }
        public List<StaffShiftSummaryResponse>? ShiftSummary { get; set; }
        public List<StaffAttendanceSummaryResponse>? AttendanceSummary { get; set; }
    }
}
