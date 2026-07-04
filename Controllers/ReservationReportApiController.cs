using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: ReservationReportApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationReportApiController : ControllerBase
    {
        private readonly IReservationReportService _service;

        public ReservationReportApiController(IReservationReportService service)
        {
            _service = service;
        }

        [HttpGet("GetReservationReport")]
        public async Task<IActionResult> GetReservationReport(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _service.GetReservationReportAsync(fromDate, toDate, pageNumber, pageSize);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
