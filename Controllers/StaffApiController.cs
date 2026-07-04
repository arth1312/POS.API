using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: StaffApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class StaffApiController : ControllerBase
    {
        private readonly IStaffService _service;

        public StaffApiController(IStaffService service)
        {
            _service = service;
        }

        [HttpGet("GetStaffById/{publicId}")]
        public async Task<IActionResult> GetStaffById(Guid publicId, [FromQuery] bool includeDropdowns = false)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId, includeDropdowns);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetStaff")]
        public async Task<IActionResult> GetStaff([FromQuery] string? searchText = null, [FromQuery] string? sortBy = "FullName", [FromQuery] string? sortOrder = "ASC", [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, sortBy, sortOrder, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddStaff")]
        public async Task<IActionResult> AddStaff([FromBody] StaffInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditStaff")]
        public async Task<IActionResult> EditStaff([FromBody] StaffUpdateRequest model)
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

        [HttpDelete("DeleteStaff/{publicId}")]
        public async Task<IActionResult> DeleteStaff(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

        [HttpGet("VerifyPin")]
        public async Task<IActionResult> VerifyPin([FromQuery] string pin)
        {
            if (string.IsNullOrEmpty(pin))
                return BadRequest("PIN is required");

            var result = await _service.VerifyPinAsync(pin);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("BulkDelete")]
        public async Task<IActionResult> BulkDelete([FromBody] BulkDeleteRequest request)
        {
            if (request == null || request.PublicIds == null || !request.PublicIds.Any())
                return BadRequest("Invalid request or empty PublicIds list");

            var result = await _service.BulkDeleteAsync(request);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

    }
}