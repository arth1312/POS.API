using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IStaffReportService
    // ==========================================
    public interface IStaffReportService
    {
        Task<ApiResponse<StaffReportResponse>> GetStaffReportAsync(DateTime? fromDate, DateTime? toDate);
    }
}
