using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: StaffReportApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class StaffReportApiController : ControllerBase
    {
        private readonly IStaffReportService _service;

        public StaffReportApiController(IStaffReportService service)
        {
            _service = service;
        }

        [HttpGet("GetStaffReport")]
        public async Task<IActionResult> GetStaffReport(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var result = await _service.GetStaffReportAsync(fromDate, toDate);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
