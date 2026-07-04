using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IComboDetailService
    // ==========================================
    public interface IComboDetailService
    {
        Task<ApiResponse<ComboDetailResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<ComboDetailResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<ComboDetailResponse>> InsertAsync(ComboDetailInsertRequest request);
        Task<ApiResponse<ComboDetailResponse>> UpdateAsync(ComboDetailUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }
}
