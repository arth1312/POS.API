using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductRecipeApiController : ControllerBase
    {
        private readonly IProductRecipeService _service;

        public ProductRecipeApiController(IProductRecipeService service)
        {
            _service = service;
        }

        [HttpGet("GetProductDropdown")]
        public async Task<IActionResult> GetProductDropdown([FromQuery] string? productType = null)
        {
            var result = await _service.GetProductDropdownAsync(productType);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetRecipe/{finishProductPublicId}")]
        public async Task<IActionResult> GetRecipe(Guid finishProductPublicId)
        {
            if (finishProductPublicId == Guid.Empty)
                return BadRequest("Invalid FinishProductPublicId");

            var result = await _service.GetRecipeAsync(finishProductPublicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("SaveRecipe")]
        public async Task<IActionResult> SaveRecipe([FromBody] ProductRecipeRequest request)
        {
            if (request == null)
                return BadRequest("Invalid request body");

            if (request.FinishProductPublicId == Guid.Empty)
                return BadRequest("Invalid FinishProductPublicId");

            // For now hardcoding CreatedBy as "Admin" or fetching from user context
            // You can replace "Admin" with actual logic to get user name
            string createdBy = "Admin"; 

            var result = await _service.SaveRecipeAsync(request, createdBy);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpDelete("DeleteRecipe/{finishProductPublicId}")]
        public async Task<IActionResult> DeleteRecipe(Guid finishProductPublicId)
        {
            if (finishProductPublicId == Guid.Empty)
                return BadRequest("Invalid FinishProductPublicId");

            var result = await _service.DeleteRecipeAsync(finishProductPublicId);
            return Ok(result);
        }
    }
}
