using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: PaymentMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentMasterApiController : ControllerBase
    {
        private readonly IPaymentMasterService _service;

        public PaymentMasterApiController(IPaymentMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetPaymentMasterById/{publicId}")]
        public async Task<IActionResult> GetPaymentMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetPaymentMaster")]
        public async Task<IActionResult> GetPaymentMaster([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddPaymentMaster")]
        public async Task<IActionResult> AddPaymentMaster([FromBody] PaymentMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditPaymentMaster")]
        public async Task<IActionResult> EditPaymentMaster([FromBody] PaymentMasterUpdateRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.PublicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.UpdateAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeletePaymentMaster/{publicId}")]
        public async Task<IActionResult> DeletePaymentMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

    }
}