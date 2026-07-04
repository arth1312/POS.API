using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface ITaxOverrideService
    {
        Task<ApiResponse<List<TaxOverrideLogResponse>>> GetOverrideLogsAsync(int? orderId = null);
        Task<ApiResponse<object>> InsertOverrideLogAsync(TaxOverrideInsertRequest request);
        Task<ApiResponse<VerifyPinResponse>> VerifyManagerPinAsync(string pin);
    }
}
