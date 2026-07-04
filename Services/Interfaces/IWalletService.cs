using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface IWalletService
    {
        Task<ApiResponse<object>> ProcessTransactionAsync(ProcessWalletTransactionRequest request);
        Task<ApiResponse<WalletBalanceDataResponse>> GetBalanceAsync(Guid publicId, int pageNumber = 1, int pageSize = 25);
        Task<ApiResponse<object>> DeleteTransactionAsync(Guid publicId, string updatedBy);
        Task<ApiResponse<ExportResult>> ExportTransactionsAsync(Guid publicId, string format, string customerName = "");
    }
}
