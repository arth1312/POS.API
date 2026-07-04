using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletApiController : ControllerBase
    {
        private readonly IWalletService _walletService;

        public WalletApiController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpPost("ProcessTransaction")]
        public async Task<IActionResult> ProcessTransaction([FromBody] ProcessWalletTransactionRequest request)
        {
            if (request == null || request.PublicId == Guid.Empty || request.Amount <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid request data",
                    StatusCode = 400
                });
            }

            var result = await _walletService.ProcessTransactionAsync(request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("GetBalance/{publicId}")]
        public async Task<IActionResult> GetBalance(Guid publicId, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 25)
        {
            if (publicId == Guid.Empty)
            {
                return BadRequest(new ApiResponse<WalletBalanceDataResponse>
                {
                    Success = false,
                    Message = "Valid PublicId is required",
                    StatusCode = 400
                });
            }

            var result = await _walletService.GetBalanceAsync(publicId, pageNumber, pageSize);

            if (!result.Success)
            {
                if (result.StatusCode == 404)
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpDelete("DeleteTransaction")]
        public async Task<IActionResult> DeleteTransaction([FromBody] DeleteWalletTransactionRequest request)
        {
            if (request == null || request.PublicId == Guid.Empty || string.IsNullOrEmpty(request.UpdatedBy))
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Valid PublicId and UpdatedBy are required",
                    StatusCode = 400
                });
            }

            var result = await _walletService.DeleteTransactionAsync(request.PublicId, request.UpdatedBy);

            if (!result.Success)
            {
                if (result.StatusCode == 404)
                {
                    return NotFound(result);
                }
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpGet("Export/{publicId}")]
        public async Task<IActionResult> ExportTransactions(Guid publicId, [FromQuery] string format = "csv", [FromQuery] string customerName = "")
        {
            if (publicId == Guid.Empty)
            {
                return BadRequest("Valid PublicId is required");
            }

            var result = await _walletService.ExportTransactionsAsync(publicId, format, customerName);

            if (!result.Success)
            {
                return BadRequest(result.Message);
            }

            var exportData = result.Data;
            return File(exportData.FileContents, exportData.ContentType, exportData.FileName);
        }
    }
}
