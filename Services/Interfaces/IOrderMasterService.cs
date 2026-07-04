using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IOrderMasterService
    // ==========================================
    public interface IOrderMasterService
    {
        Task<ApiResponse<OrderMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<OrderMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<OrderMasterResponse>> InsertAsync(OrderMasterInsertRequest request);
        Task<ApiResponse<OrderMasterResponse>> UpdateAsync(OrderMasterUpdateRequest request);
        Task<ApiResponse<object>> UpdateDeliveryStatusAsync(UpdateDeliveryStatusRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
        Task<ApiResponse<OrderTrackerResponse>> GetOrderTrackerAsync(Guid publicId);
        Task<ApiResponse<OrderTrackerResponse>> GetByTrackingNumberAsync(string trackingNumber);
    }

}