using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using POS.Services.Interfaces;
using POS.Models;

namespace POS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SettingsApiController : ControllerBase
    {
        private readonly ISettingsService _service;

        public SettingsApiController(ISettingsService service)
        {
            _service = service;
        }

        [HttpGet("GetSettings")]
        public async Task<IActionResult> GetSettings([FromQuery] string? settingKey = null)
        {
            var response = await _service.GetSettingsAsync(settingKey);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("UpdateSetting")]
        public async Task<IActionResult> UpdateSetting([FromBody] UpdateSettingRequest request)
        {
            var response = await _service.UpdateSettingAsync(request);
            return StatusCode(response.StatusCode, response);
        }
    }
}
