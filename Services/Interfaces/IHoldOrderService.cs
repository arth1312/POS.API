using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface IHoldOrderService
    {
        Task<ApiResponse<HoldOrderResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<HoldOrderResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<HoldOrderResponse>> InsertAsync(HoldOrderInsertRequest request);
        Task<ApiResponse<HoldOrderResponse>> UpdateAsync(HoldOrderUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }
}
