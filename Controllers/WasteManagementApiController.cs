using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WasteManagementApiController : ControllerBase
    {
        private readonly IWasteManagementService _service;

        public WasteManagementApiController(IWasteManagementService service)
        {
            _service = service;
        }

        [HttpPost("ManageWaste")]
        public async Task<IActionResult> ManageWaste([FromBody] WasteManagementRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.ManageWasteAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet("GetWasteReport")]
        public async Task<IActionResult> GetWasteReport([FromQuery] DateTime? fromDate = null, [FromQuery] DateTime? toDate = null)
        {
            var result = await _service.GetWasteReportAsync(fromDate, toDate);
            return Ok(result);
        }
    }
}
