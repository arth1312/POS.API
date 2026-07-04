using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: FloorMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class FloorMasterApiController : ControllerBase
    {
        private readonly IFloorMasterService _service;

        public FloorMasterApiController(IFloorMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetFloorMasterById/{publicId}")]
        public async Task<IActionResult> GetFloorMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetFloorMaster")]
        public async Task<IActionResult> GetFloorMaster([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddFloorMaster")]
        public async Task<IActionResult> AddFloorMaster([FromBody] FloorMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditFloorMaster")]
        public async Task<IActionResult> EditFloorMaster([FromBody] FloorMasterUpdateRequest model)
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

        [HttpDelete("DeleteFloorMaster/{publicId}")]
        public async Task<IActionResult> DeleteFloorMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

    }
}