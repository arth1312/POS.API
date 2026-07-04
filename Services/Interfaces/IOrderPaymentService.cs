using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IOrderPaymentService
    // ==========================================
    public interface IOrderPaymentService
    {
        Task<ApiResponse<OrderPaymentResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<OrderPaymentResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<OrderPaymentResponse>> InsertAsync(OrderPaymentInsertRequest request);
        Task<ApiResponse<OrderPaymentResponse>> UpdateAsync(OrderPaymentUpdateRequest request);
        Task<ApiResponse<object>> ProcessPaymentAsync(ProcessPaymentRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}