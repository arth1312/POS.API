using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: UnitsApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class UnitsApiController : ControllerBase
    {
        private readonly IUnitsService _service;

        public UnitsApiController(IUnitsService service)
        {
            _service = service;
        }

        [HttpGet("GetUnitsById/{publicID}")]
        public async Task<IActionResult> GetUnitsById(Guid publicID)
        {
            if (publicID == Guid.Empty)
                return BadRequest("Invalid PublicID");

            var result = await _service.GetByIdAsync(publicID);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetUnits")]
        public async Task<IActionResult> GetUnits([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddUnits")]
        public async Task<IActionResult> AddUnits([FromBody] UnitsInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditUnits")]
        public async Task<IActionResult> EditUnits([FromBody] UnitsUpdateRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.PublicID == Guid.Empty)
                return BadRequest("Invalid PublicID");

            var result = await _service.UpdateAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeleteUnits/{publicID}")]
        public async Task<IActionResult> DeleteUnits(Guid publicID)
        {
            if (publicID == Guid.Empty)
                return BadRequest("Invalid PublicID");

            var result = await _service.DeleteAsync(publicID);
            return Ok(result);
        }

    }
}