using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: SalesReportApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class SalesReportApiController : ControllerBase
    {
        private readonly ISalesReportService _service;

        public SalesReportApiController(ISalesReportService service)
        {
            _service = service;
        }

        [HttpGet("GetSalesReport")]
        public async Task<IActionResult> GetSalesReport(
            [FromQuery] DateTime? fromDate = null,
            [FromQuery] DateTime? toDate = null)
        {
            var result = await _service.GetSalesReportAsync(fromDate, toDate);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
