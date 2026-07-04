using System.Data;
using System.Text.Json;
using POS.Helpers; // Corrected namespace
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IUnitsService
    // ==========================================
    public interface IUnitsService
    {
        Task<ApiResponse<UnitsResponse>> GetByIdAsync(Guid publicID);
        Task<ApiResponse<List<UnitsResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<UnitsResponse>> InsertAsync(UnitsInsertRequest request);
        Task<ApiResponse<UnitsResponse>> UpdateAsync(UnitsUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicID);
    }

}