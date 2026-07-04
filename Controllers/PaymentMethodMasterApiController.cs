using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: PaymentMethodMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentMethodMasterApiController : ControllerBase
    {
        private readonly IPaymentMethodMasterService _service;

        public PaymentMethodMasterApiController(IPaymentMethodMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetPaymentMethodMasterById/{publicId}")]
        public async Task<IActionResult> GetPaymentMethodMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetPaymentMethodMaster")]
        public async Task<IActionResult> GetPaymentMethodMaster([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddPaymentMethodMaster")]
        public async Task<IActionResult> AddPaymentMethodMaster([FromBody] PaymentMethodMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditPaymentMethodMaster")]
        public async Task<IActionResult> EditPaymentMethodMaster([FromBody] PaymentMethodMasterUpdateRequest model)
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

        [HttpDelete("DeletePaymentMethodMaster/{publicId}")]
        public async Task<IActionResult> DeletePaymentMethodMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

    }
}