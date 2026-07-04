using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Service Interface: IDashboardService
    // ==========================================
    public interface IDashboardService
    {
        Task<ApiResponse<DashboardSummaryResponse>> GetDashboardSummaryAsync(DateTime? fromDate, DateTime? toDate);
        Task<ApiResponse<List<DashboardPopularDishResponse>>> GetDashboardPopularDishesAsync(int topCount);
        Task<ApiResponse<List<DashboardOverviewChartResponse>>> GetDashboardOverviewChartAsync(string viewType);
        Task<ApiResponse<DashboardTableStatusResponse>> GetDashboardTableStatusAsync();
        Task<ApiResponse<DashboardInventoryAlertResponse>> GetDashboardInventoryAlertAsync(int lowStockLimit);
        Task<ApiResponse<List<DashboardOverviewExportResponse>>> GetDashboardOverviewExportAsync(string filterType);
    }
}
