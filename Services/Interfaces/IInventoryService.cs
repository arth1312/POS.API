using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using POS.Helpers; // Corrected namespace
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IInventoryService
    // ==========================================
    public interface IInventoryService
    {
        Task<ApiResponse<InventoryResponse>> GetByIdAsync(Guid publicID);
        Task<ApiResponse<List<InventoryResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20,
            string? status = "All", int? categoryId = null, int? unitId = null, string? stockStatus = null,
            int? minQuantity = null, decimal? minPrice = null, decimal? maxPrice = null);
        Task<ApiResponse<InventoryResponse>> InsertAsync(InventoryInsertRequest request, List<IFormFile>? files = null);
        Task<ApiResponse<InventoryResponse>> UpdateAsync(InventoryUpdateRequest request, List<IFormFile>? files = null);
        Task<ApiResponse<object>> DeleteAsync(Guid publicID);
    }

}