using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: TableMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class TableMasterApiController : ControllerBase
    {
        private readonly ITableMasterService _service;

        public TableMasterApiController(ITableMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetTableMasterById/{publicId}")]
        public async Task<IActionResult> GetTableMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetTableMaster")]
        public async Task<IActionResult> GetTableMaster([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddTableMaster")]
        public async Task<IActionResult> AddTableMaster([FromBody] TableMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditTableMaster")]
        public async Task<IActionResult> EditTableMaster([FromBody] TableMasterUpdateRequest model)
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

        [HttpDelete("DeleteTableMaster/{publicId}")]
        public async Task<IActionResult> DeleteTableMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

    }
}