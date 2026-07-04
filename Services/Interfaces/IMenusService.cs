using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IMenusService
    // ==========================================
    public interface IMenusService
    {
        Task<ApiResponse<MenusResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<MenusResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<MenusResponse>> InsertAsync(MenusInsertRequest request);
        Task<ApiResponse<MenusResponse>> UpdateAsync(MenusUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}