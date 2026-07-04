using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: CustomerMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerMasterApiController : ControllerBase
    {
        private readonly ICustomerMasterService _service;

        public CustomerMasterApiController(ICustomerMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetCustomerMasterById/{publicId}")]
        public async Task<IActionResult> GetCustomerMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetCustomerMaster")]
        public async Task<IActionResult> GetCustomerMaster([FromQuery] string? searchText = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddCustomerMaster")]
        public async Task<IActionResult> AddCustomerMaster([FromBody] CustomerMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditCustomerMaster")]
        public async Task<IActionResult> EditCustomerMaster([FromBody] CustomerMasterUpdateRequest model)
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

        [HttpDelete("DeleteCustomerMaster/{publicId}")]
        public async Task<IActionResult> DeleteCustomerMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

    }
}