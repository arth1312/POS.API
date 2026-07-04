using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: DashboardReportApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardReportApiController : ControllerBase
    {
        private readonly IDashboardReportService _service;

        public DashboardReportApiController(IDashboardReportService service)
        {
            _service = service;
        }

        [HttpGet("GetDashboardReport")]
        public async Task<IActionResult> GetDashboardReport(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var result = await _service.GetDashboardReportAsync(fromDate, toDate);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
