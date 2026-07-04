using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: InventoryApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryApiController : ControllerBase
    {
        private readonly IInventoryService _service;

        public InventoryApiController(IInventoryService service)
        {
            _service = service;
        }

        [HttpGet("GetInventoryById/{publicID}")]
        public async Task<IActionResult> GetInventoryById(Guid publicID)
        {
            if (publicID == Guid.Empty)
                return BadRequest("Invalid PublicID");

            var result = await _service.GetByIdAsync(publicID);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetInventory")]
        public async Task<IActionResult> GetInventory(
            [FromQuery] string? searchText = null, 
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 20,
            [FromQuery] string status = "All",
            [FromQuery] int? categoryId = null,
            [FromQuery] int? unitId = null,
            [FromQuery] string? stockStatus = null,
            [FromQuery] int? minQuantity = null,
            [FromQuery] decimal? minPrice = null,
            [FromQuery] decimal? maxPrice = null)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize, status, categoryId, unitId, stockStatus, minQuantity, minPrice, maxPrice);
            return Ok(result);
        }

        [HttpPost("AddInventory")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddInventory([FromForm] InventoryInsertRequest model, [FromForm] List<IFormFile> files)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model, files);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditInventory")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EditInventory([FromForm] InventoryUpdateRequest model, [FromForm] List<IFormFile> files)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.PublicID == Guid.Empty)
                return BadRequest("Invalid PublicID");

            var result = await _service.UpdateAsync(model, files);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeleteInventory/{publicID}")]
        public async Task<IActionResult> DeleteInventory(Guid publicID)
        {
            if (publicID == Guid.Empty)
                return BadRequest("Invalid PublicID");

            var result = await _service.DeleteAsync(publicID);
            return Ok(result);
        }

    }
}