using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using POS.Services.Interfaces;
using POS.Models;

namespace POS.Controllers
{
    [ApiController]
    [Route("api/TaxOverrideApi")]
    public class TaxOverrideApiController : ControllerBase
    {
        private readonly ITaxOverrideService _service;

        public TaxOverrideApiController(ITaxOverrideService service)
        {
            _service = service;
        }

        [HttpGet("GetOverrideLogs")]
        public async Task<IActionResult> GetOverrideLogs([FromQuery] int? orderId = null)
        {
            var response = await _service.GetOverrideLogsAsync(orderId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("AddOverrideLog")]
        public async Task<IActionResult> AddOverrideLog([FromBody] TaxOverrideInsertRequest request)
        {
            var response = await _service.InsertOverrideLogAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("VerifyManagerPin")]
        public async Task<IActionResult> VerifyManagerPin([FromBody] VerifyManagerPinRequest request)
        {
            var response = await _service.VerifyManagerPinAsync(request.Pin);
            return StatusCode(response.StatusCode, response);
        }
    }
}
