using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: OrderPaymentApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class OrderPaymentApiController : ControllerBase
    {
        private readonly IOrderPaymentService _service;

        public OrderPaymentApiController(IOrderPaymentService service)
        {
            _service = service;
        }

        [HttpGet("GetOrderPaymentById/{publicId}")]
        public async Task<IActionResult> GetOrderPaymentById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetOrderPayment")]
        public async Task<IActionResult> GetOrderPayment([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddOrderPayment")]
        public async Task<IActionResult> AddOrderPayment([FromBody] OrderPaymentInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditOrderPayment")]
        public async Task<IActionResult> EditOrderPayment([FromBody] OrderPaymentUpdateRequest model)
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

        [HttpPost("ProcessPayment")]
        public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.ProcessPaymentAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeleteOrderPayment/{publicId}")]
        public async Task<IActionResult> DeleteOrderPayment(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

    }
}