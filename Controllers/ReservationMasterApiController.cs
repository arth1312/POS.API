using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: ReservationMasterApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationMasterApiController : ControllerBase
    {
        private readonly IReservationMasterService _service;

        public ReservationMasterApiController(IReservationMasterService service)
        {
            _service = service;
        }

        [HttpGet("GetReservationMasterById/{publicId}")]
        public async Task<IActionResult> GetReservationMasterById(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.GetByIdAsync(publicId);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetReservationMaster")]
        public async Task<IActionResult> GetReservationMaster([FromQuery] string? searchText = null, [FromQuery] string? reservationDate = null, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(searchText, reservationDate, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("AddReservationMaster")]
        public async Task<IActionResult> AddReservationMaster([FromBody] ReservationMasterInsertRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.InsertAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPut("EditReservationMaster")]
        public async Task<IActionResult> EditReservationMaster([FromBody] ReservationMasterUpdateRequest model)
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

        [HttpDelete("DeleteReservationMaster/{publicId}")]
        public async Task<IActionResult> DeleteReservationMaster(Guid publicId)
        {
            if (publicId == Guid.Empty)
                return BadRequest("Invalid PublicId");

            var result = await _service.DeleteAsync(publicId);
            return Ok(result);
        }

        [HttpPost("SendReminders")]
        public async Task<IActionResult> SendReminders()
        {
            var result = await _service.SendReservationRemindersAsync();
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}