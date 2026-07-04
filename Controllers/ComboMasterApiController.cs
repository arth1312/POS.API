using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: ComboMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class ComboMasterApiController : ControllerBase
    {
        private readonly IComboMasterService _service;

        public ComboMasterApiController(IComboMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetComboMasterById/{publicId}")]
        public async Task<IActionResult> GetComboMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetComboMaster")]
        public async Task<IActionResult> GetComboMaster([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddComboMaster")]
        public async Task<IActionResult> AddComboMaster([FromBody] ComboMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return BadRequest(new { Message = "Validation Failed", Errors = errors });
            }

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditComboMaster")]
        public async Task<IActionResult> EditComboMaster([FromBody] ComboMasterUpdateRequest model)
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

        [HttpDelete("DeleteComboMaster/{publicId}")]
        public async Task<IActionResult> DeleteComboMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

        [HttpPost("UpdateStockAfterOrder")]
        public async Task<IActionResult> UpdateStockAfterOrder([FromBody] ComboStockUpdateRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.UpdateStockAfterOrderAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
