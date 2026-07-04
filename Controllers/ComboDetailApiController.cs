using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: ComboDetailApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class ComboDetailApiController : ControllerBase
    {
        private readonly IComboDetailService _service;

        public ComboDetailApiController(IComboDetailService service)
        {
            _service = service;
        }

        [HttpGet("GetComboDetailById/{publicId}")]
        public async Task<IActionResult> GetComboDetailById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetComboDetail")]
        public async Task<IActionResult> GetComboDetail([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddComboDetail")]
        public async Task<IActionResult> AddComboDetail([FromBody] ComboDetailInsertRequest model)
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

        [HttpPut("EditComboDetail")]
        public async Task<IActionResult> EditComboDetail([FromBody] ComboDetailUpdateRequest model)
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

        [HttpDelete("DeleteComboDetail/{publicId}")]
        public async Task<IActionResult> DeleteComboDetail(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }
    }
}
