using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IOrderDetailService
    // ==========================================
    public interface IOrderDetailService
    {
        Task<ApiResponse<OrderDetailResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<OrderDetailResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<OrderDetailResponse>> InsertAsync(OrderDetailInsertRequest request);
        Task<ApiResponse<OrderDetailResponse>> UpdateAsync(OrderDetailUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
        Task<ApiResponse<object>> UpdateKitchenStatusAsync(UpdateKitchenStatusRequest request);
    }

}