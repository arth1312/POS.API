using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: OrderMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class OrderMasterApiController : ControllerBase
    {
        private readonly IOrderMasterService _service;

        public OrderMasterApiController(IOrderMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetOrderMasterById/{publicId}")]
        public async Task<IActionResult> GetOrderMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetOrderMaster")]
        public async Task<IActionResult> GetOrderMaster([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddOrderMaster")]
        public async Task<IActionResult> AddOrderMaster([FromBody] OrderMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditOrderMaster")]
        public async Task<IActionResult> EditOrderMaster([FromBody] OrderMasterUpdateRequest model)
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

        [HttpPut("UpdateDeliveryStatus")]
        public async Task<IActionResult> UpdateDeliveryStatus([FromBody] UpdateDeliveryStatusRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.PublicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.UpdateDeliveryStatusAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeleteOrderMaster/{publicId}")]
        public async Task<IActionResult> DeleteOrderMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

        [HttpGet("GetOrderTracker/{publicId}")]
        public async Task<IActionResult> GetOrderTracker(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetOrderTrackerAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetByTrackingNumber/{trackingNumber}")]
        public async Task<IActionResult> GetByTrackingNumber(string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(trackingNumber))
                return BadRequest("Invalid tracking number");

            var result = await _service.GetByTrackingNumberAsync(trackingNumber);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

    }
}