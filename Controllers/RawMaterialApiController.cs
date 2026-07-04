using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: RawMaterialApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class RawMaterialApiController : ControllerBase
    {
        private readonly IRawMaterialService _service;

        public RawMaterialApiController(IRawMaterialService service)
        {
            _service = service;
        }

        // ==========================================
        // Get RawMaterial By Id (PublicId)
        // ==========================================
        [HttpGet("GetRawMaterialById/{publicId}")]
        public async Task<IActionResult> GetRawMaterialById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ==========================================
        // Get All RawMaterials (Pagination + Search)
        // ==========================================
        [HttpGet("GetRawMaterials")]
        public async Task<IActionResult> GetRawMaterials(
            [FromQuery] string? searchText = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        // ==========================================
        // Add RawMaterial
        // ==========================================
        [HttpPost("AddRawMaterial")]
        public async Task<IActionResult> AddRawMaterial([FromBody] RawMaterialInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(new
                {
                    Message = "Validation Failed",
                    Errors = errors
                });
            }

            // Fallback CreatedBy
            if (string.IsNullOrEmpty(model.RawMaterial.CreatedBy))
            {
                model.RawMaterial.CreatedBy = User.Identity?.Name ?? "Admin";
            }

            var result = await _service.InsertAsync(model);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ==========================================
        // Edit RawMaterial
        // ==========================================
        [HttpPut("EditRawMaterial")]
        public async Task<IActionResult> EditRawMaterial([FromBody] RawMaterialUpdateRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            if (model.PublicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            if (string.IsNullOrEmpty(model.RawMaterial.UpdatedBy))
            {
                model.RawMaterial.UpdatedBy = User.Identity?.Name ?? "Admin";
            }

            var result = await _service.UpdateAsync(model);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ==========================================
        // Delete RawMaterial (Soft Delete)
        // ==========================================
        [HttpDelete("DeleteRawMaterial/{publicId}")]
        public async Task<IActionResult> DeleteRawMaterial(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var updatedBy = User.Identity?.Name ?? "Admin";
            var result = await _service.DeleteAsync(publicId, updatedBy);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}