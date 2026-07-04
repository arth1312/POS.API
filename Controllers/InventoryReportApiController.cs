using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    // ==========================================
    // API Controller: InventoryReportApiController
    // ==========================================
    [ApiController]
    [Route("api/[controller]")]
    public class InventoryReportApiController : ControllerBase
    {
        private readonly IInventoryReportService _service;

        public InventoryReportApiController(IInventoryReportService service)
        {
            _service = service;
        }

        [HttpGet("GetInventoryReport")]
        public async Task<IActionResult> GetInventoryReport()
        {
            var result = await _service.GetInventoryReportAsync();
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
