using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IInventoryReportService
    // ==========================================
    public interface IInventoryReportService
    {
        Task<ApiResponse<InventoryReportResponse>> GetInventoryReportAsync();
    }
}
