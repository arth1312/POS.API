using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IPaymentMasterService
    // ==========================================
    public interface IPaymentMasterService
    {
        Task<ApiResponse<PaymentMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<PaymentMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<PaymentMasterResponse>> InsertAsync(PaymentMasterInsertRequest request);
        Task<ApiResponse<PaymentMasterResponse>> UpdateAsync(PaymentMasterUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}