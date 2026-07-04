using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IRolesService
    // ==========================================
    public interface IRolesService
    {
        Task<ApiResponse<RolesResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<RolesResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<RolesResponse>> InsertAsync(RolesInsertRequest request);
        Task<ApiResponse<RolesResponse>> UpdateAsync(RolesUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}