using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: ISalesReportService
    // ==========================================
    public interface ISalesReportService
    {
        Task<ApiResponse<SalesReportResponse>> GetSalesReportAsync(DateTime? fromDate, DateTime? toDate);
    }
}
