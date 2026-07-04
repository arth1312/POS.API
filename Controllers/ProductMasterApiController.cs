using Microsoft.AspNetCore.Mvc;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: ProductMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class ProductMasterApiController : ControllerBase
    {
        private readonly IProductMasterService _service;

        public ProductMasterApiController(IProductMasterService service)
        {
            _service = service;
        }

        // ==========================================
        // Get Product By Id (PublicId)
        // ==========================================
        [HttpGet("GetProductById/{publicId}")]
        public async Task<IActionResult> GetProductById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ==========================================
        // Get All Products (Pagination + Search)
        // ==========================================
        [HttpGet("GetProducts")]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? searchText = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        // ==========================================
        // Add Product
        // ==========================================
        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromBody] ProductMasterInsertRequest model)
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

            var result = await _service.InsertAsync(model);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        // ==========================================
        // Edit Product
        // ==========================================
        [HttpPut("EditProduct")]
        public async Task<IActionResult> EditProduct([FromBody] ProductMasterUpdateRequest model)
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

        // ==========================================
        // Delete Product (Soft Delete)
        // ==========================================
        [HttpDelete("DeleteProduct/{publicId}")]
        public async Task<IActionResult> DeleteProduct(Guid publicId)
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