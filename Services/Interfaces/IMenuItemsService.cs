using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IMenuItemsService
    // ==========================================
    public interface IMenuItemsService
    {
        Task<ApiResponse<MenuItemsResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<MenuItemsResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20, string? categoryName = null, string? menuName = null);

        Task<ApiResponse<MenuItemsResponse>> InsertAsync(MenuItemsInsertRequest request);
        Task<ApiResponse<MenuItemsResponse>> UpdateAsync(MenuItemsUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
        Task<ApiResponse<object>> BulkDeleteAsync(BulkDeleteRequest request);
    }

}