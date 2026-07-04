using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IDashboardReportService
    // ==========================================
    public interface IDashboardReportService
    {
        Task<ApiResponse<DashboardReportResponse>> GetDashboardReportAsync(DateTime? fromDate, DateTime? toDate);
    }
}
