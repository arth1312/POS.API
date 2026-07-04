using Microsoft.AspNetCore.Mvc;
using POS.Models;
using POS.Services.Interfaces;
using POS.ViewModel;

namespace POS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardApiController : ControllerBase
    {
        private readonly IDashboardService _service;

        public DashboardApiController(IDashboardService service)
        {
            _service = service;
        }

        [HttpGet("GetDashboardSummary")]
        public async Task<IActionResult> GetDashboardSummary([FromQuery] DashboardSummaryViewModel model)
        {
            var result = await _service.GetDashboardSummaryAsync(model.FromDate, model.ToDate);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("GetDashboardPopularDishes")]
        public async Task<IActionResult> GetDashboardPopularDishes([FromQuery] DashboardPopularDishesViewModel model)
        {
            var result = await _service.GetDashboardPopularDishesAsync(model.TopCount);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("GetDashboardOverviewChart")]
        public async Task<IActionResult> GetDashboardOverviewChart([FromQuery] DashboardOverviewChartViewModel model)
        {
            var result = await _service.GetDashboardOverviewChartAsync(model.ViewType);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("GetDashboardTableStatus")]
        public async Task<IActionResult> GetDashboardTableStatus()
        {
            var result = await _service.GetDashboardTableStatusAsync();
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("GetDashboardInventoryAlert")]
        public async Task<IActionResult> GetDashboardInventoryAlert([FromQuery] DashboardInventoryAlertViewModel model)
        {
            var result = await _service.GetDashboardInventoryAlertAsync(model.LowStockLimit);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }

        [HttpGet("ExportOverview")]
        public async Task<IActionResult> ExportOverview([FromQuery] string filterType = "Monthly")
        {
            var result = await _service.GetDashboardOverviewExportAsync(filterType);
            if (!result.Success) return BadRequest(result);
            return Ok(result);
        }
    }
}
