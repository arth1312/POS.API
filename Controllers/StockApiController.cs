using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StockApiController : ControllerBase
    {
        private readonly IStockService _service;

        public StockApiController(IStockService service)
        {
            _service = service;
        }

        [HttpPost("UpdateStock")]
        public async Task<IActionResult> UpdateStock([FromBody] UpdateStockRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.UpdateStockAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("Production")]
        public async Task<IActionResult> RunProduction([FromBody] ProductionRequest model)
        {
            if (model == null)
                return BadRequest("Invalid request body");

            var result = await _service.RunProductionAsync(model);
            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}
