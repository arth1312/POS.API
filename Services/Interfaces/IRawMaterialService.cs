using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IRawMaterialService
    // ==========================================
    public interface IRawMaterialService
    {
        Task<ApiResponse<RawMaterialResponse>> GetByIdAsync(Guid publicId);

        Task<ApiResponse<List<RawMaterialResponse>>> GetAllAsync(
            string? searchText = null,
            int pageNumber = 1,
            int pageSize = 20
        );

        Task<ApiResponse<RawMaterialResponse>> InsertAsync(RawMaterialInsertRequest request);

        Task<ApiResponse<RawMaterialResponse>> UpdateAsync(RawMaterialUpdateRequest request);

        Task<ApiResponse<object>> DeleteAsync(Guid publicId, string updatedBy);
    }
}