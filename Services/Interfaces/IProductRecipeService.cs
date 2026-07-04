using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface IProductRecipeService
    {
        Task<ApiResponse<List<ProductDropdownResponse>>> GetProductDropdownAsync(string? productType = null);
        Task<ApiResponse<object>> SaveRecipeAsync(ProductRecipeRequest request, string createdBy);
        Task<ApiResponse<List<ProductRecipeResponse>>> GetRecipeAsync(Guid finishProductPublicId);
        Task<ApiResponse<object>> DeleteRecipeAsync(Guid finishProductPublicId);
    }
}
