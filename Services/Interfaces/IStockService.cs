using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface IStockService
    {
        Task<ApiResponse<object>> UpdateStockAsync(UpdateStockRequest request);
        Task<ApiResponse<object>> RunProductionAsync(ProductionRequest request);
        Task<ApiResponse<object>> GetStockCheckAsync();
    }
}
