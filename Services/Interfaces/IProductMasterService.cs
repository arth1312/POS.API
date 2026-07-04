using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IProductMasterService
    // ==========================================
    public interface IProductMasterService
    {
        Task<ApiResponse<ProductMasterResponse>> GetByIdAsync(Guid publicId);

        Task<ApiResponse<List<ProductMasterResponse>>> GetAllAsync(
            string? searchText = null,
            int pageNumber = 1,
            int pageSize = 20
        );

        Task<ApiResponse<ProductMasterResponse>> InsertAsync(ProductMasterInsertRequest request);

        Task<ApiResponse<ProductMasterResponse>> UpdateAsync(ProductMasterUpdateRequest request);

        Task<ApiResponse<object>> DeleteAsync(Guid publicId, string updatedBy);
    }
}