using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IComboMasterService
    // ==========================================
    public interface IComboMasterService
    {
        Task<ApiResponse<ComboMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<ComboMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<ComboMasterResponse>> InsertAsync(ComboMasterInsertRequest request);
        Task<ApiResponse<ComboMasterResponse>> UpdateAsync(ComboMasterUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
        Task<ApiResponse<object>> UpdateStockAfterOrderAsync(ComboStockUpdateRequest request);
    }
}
