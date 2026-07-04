using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IReservationReportService
    // ==========================================
    public interface IReservationReportService
    {
        Task<ApiResponse<ReservationReportResponse>> GetReservationReportAsync(DateTime? fromDate, DateTime? toDate, int pageNumber = 1, int pageSize = 10);
    }
}
