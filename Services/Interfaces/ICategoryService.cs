using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: ICategoryService
    // ==========================================
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<CategoryResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<CategoryResponse>> InsertAsync(CategoryInsertRequest request);
        Task<ApiResponse<CategoryResponse>> UpdateAsync(CategoryUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}