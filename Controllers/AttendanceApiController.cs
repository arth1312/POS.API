using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: AttendanceApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceApiController : ControllerBase
    {
        private readonly IAttendanceService _service;

        public AttendanceApiController(IAttendanceService service)
        {
            _service = service;
        }

        [HttpGet("GetAttendanceById/{publicId}")]
        public async Task<IActionResult> GetAttendanceById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetAttendance")]
        public async Task<IActionResult> GetAttendance([FromQuery] POS.ViewModels.AttendancePaginationViewModel request)
        {
            var result = await _service.GetAllAsync(request);
            return Ok(result);
        }

        [HttpPost("AddAttendance")]
        public async Task<IActionResult> AddAttendance([FromBody] AttendanceInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditAttendance")]
        public async Task<IActionResult> EditAttendance([FromBody] AttendanceUpdateRequest model)
        {
            try {
                if (model == null)
                    return BadRequest(new ApiResponse<object> { Success = false, Message = "Invalid request body" });

                var result = await _service.UpdateAsync(model);
                if (!result.Success)
                    return BadRequest(result);

                return Ok(result);
            } catch (Exception ex) {
                return BadRequest(new ApiResponse<object> { Success = false, Message = ex.Message });
            }
        }

        [HttpDelete("DeleteAttendance/{publicId}")]
        public async Task<IActionResult> DeleteAttendance(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

    }
}