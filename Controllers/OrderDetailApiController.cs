using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: OrderDetailApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class OrderDetailApiController : ControllerBase
    {
        private readonly IOrderDetailService _service;

        public OrderDetailApiController(IOrderDetailService service)
        {
            _service = service;
        }

        [HttpGet("GetOrderDetailById/{publicId}")]
        public async Task<IActionResult> GetOrderDetailById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetOrderDetail")]
        public async Task<IActionResult> GetOrderDetail([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddOrderDetail")]
        public async Task<IActionResult> AddOrderDetail([FromBody] OrderDetailInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditOrderDetail")]
        public async Task<IActionResult> EditOrderDetail([FromBody] OrderDetailUpdateRequest model)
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

        [HttpDelete("DeleteOrderDetail/{publicId}")]
        public async Task<IActionResult> DeleteOrderDetail(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

        [HttpPut("UpdateKitchenStatus")]
        public async Task<IActionResult> UpdateKitchenStatus([FromBody] UpdateKitchenStatusRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.PublicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.UpdateKitchenStatusAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

    }
}