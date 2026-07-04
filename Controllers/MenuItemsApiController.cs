using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: MenuItemsApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class MenuItemsApiController : ControllerBase
    {
        private readonly IMenuItemsService _service;

        public MenuItemsApiController(IMenuItemsService service)
        {
            _service = service;
        }

        [HttpGet("GetMenuItemsById/{publicId}")]
        public async Task<IActionResult> GetMenuItemsById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetMenuItems")]
        public async Task<IActionResult> GetMenuItems([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, [FromQuery] string? categoryName = null, [FromQuery] string? menuName = null)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize, categoryName, menuName);
            return Ok(result);
        }

        [HttpPost("AddMenuItems")]
        public async Task<IActionResult> AddMenuItems([FromBody] MenuItemsInsertRequest model)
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

        [HttpPut("EditMenuItems")]
        public async Task<IActionResult> EditMenuItems([FromBody] MenuItemsUpdateRequest model)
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

        [HttpDelete("DeleteMenuItems/{publicId}")]
        public async Task<IActionResult> DeleteMenuItems(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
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