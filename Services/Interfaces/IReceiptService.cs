using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface IReceiptService
    {
        Task<ApiResponse<ReceiptResponse>> GetReceiptAsync(int orderId);
    }
}
