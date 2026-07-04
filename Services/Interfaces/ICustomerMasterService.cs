using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: ICustomerMasterService
    // ==========================================
    public interface ICustomerMasterService
    {
        Task<ApiResponse<CustomerMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<CustomerMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<CustomerMasterResponse>> InsertAsync(CustomerMasterInsertRequest request);
        Task<ApiResponse<CustomerMasterResponse>> UpdateAsync(CustomerMasterUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}