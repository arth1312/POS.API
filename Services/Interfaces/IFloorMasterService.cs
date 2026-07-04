using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IFloorMasterService
    // ==========================================
    public interface IFloorMasterService
    {
        Task<ApiResponse<FloorMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<FloorMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<FloorMasterResponse>> InsertAsync(FloorMasterInsertRequest request);
        Task<ApiResponse<FloorMasterResponse>> UpdateAsync(FloorMasterUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}