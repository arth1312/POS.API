using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IPaymentMethodMasterService
    // ==========================================
    public interface IPaymentMethodMasterService
    {
        Task<ApiResponse<PaymentMethodMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<PaymentMethodMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<PaymentMethodMasterResponse>> InsertAsync(PaymentMethodMasterInsertRequest request);
        Task<ApiResponse<PaymentMethodMasterResponse>> UpdateAsync(PaymentMethodMasterUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}