using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;
using POS.ViewModels;

namespace POS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceiptApiController : ControllerBase
    {
        private readonly IReceiptService _receiptService;

        public ReceiptApiController(IReceiptService receiptService)
        {
            _receiptService = receiptService;
        }

        [HttpGet("GetReceipt")]
        public async Task<IActionResult> GetReceipt([FromQuery] ReceiptRequestViewModel model)
        {
            if (model == null || model.OrderId <= 0)
            {
                return BadRequest(new ApiResponse<ReceiptResponse>
                {
                    Success = false,
                    Message = "Valid OrderId is required",
                    StatusCode = 400
                });
            }

            var result = await _receiptService.GetReceiptAsync(model.OrderId);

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
    }
}
