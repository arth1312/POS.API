using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    [Route("api/HoldOrderApi")]
    [ApiController]
    public class HoldOrderController : ControllerBase
    {
        private readonly IHoldOrderService _holdOrderService;

        public HoldOrderController(IHoldOrderService holdOrderService)
        {
            _holdOrderService = holdOrderService;
        }

        [HttpGet("GetHoldOrderById/{publicId}")]
        public async Task<IActionResult> GetById(Guid publicId)
        {
            var response = await _holdOrderService.GetByIdAsync(publicId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetHoldOrder")]
        public async Task<IActionResult> GetAll([FromQuery] string? searchText, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var response = await _holdOrderService.GetAllAsync(searchText, pageNumber, pageSize);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("AddHoldOrder")]
        public async Task<IActionResult> Insert([FromBody] HoldOrderInsertRequest request)
        {
            var response = await _holdOrderService.InsertAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("EditHoldOrder")]
        public async Task<IActionResult> Update([FromBody] HoldOrderUpdateRequest request)
        {
            var response = await _holdOrderService.UpdateAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("DeleteHoldOrder/{publicId}")]
        public async Task<IActionResult> Delete(Guid publicId)
        {
            var response = await _holdOrderService.DeleteAsync(publicId);
            return StatusCode(response.StatusCode, response);
        }
    }
}
