using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface IHoldOrderDetailService
    {
        Task<ApiResponse<HoldOrderDetailResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<HoldOrderDetailResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<HoldOrderDetailResponse>> InsertAsync(HoldOrderDetailInsertRequest request);
        Task<ApiResponse<HoldOrderDetailResponse>> UpdateAsync(HoldOrderDetailUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }
}
