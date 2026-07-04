using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Controllers
{
    [Route("api/HoldOrderDetailApi")]
    [ApiController]
    public class HoldOrderDetailController : ControllerBase
    {
        private readonly IHoldOrderDetailService _holdOrderDetailService;

        public HoldOrderDetailController(IHoldOrderDetailService holdOrderDetailService)
        {
            _holdOrderDetailService = holdOrderDetailService;
        }

        [HttpGet("GetHoldOrderDetailById/{publicId}")]
        public async Task<IActionResult> GetById(Guid publicId)
        {
            var response = await _holdOrderDetailService.GetByIdAsync(publicId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetHoldOrderDetail")]
        public async Task<IActionResult> GetAll([FromQuery] string? searchText, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20)
        {
            var response = await _holdOrderDetailService.GetAllAsync(searchText, pageNumber, pageSize);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPost("AddHoldOrderDetail")]
        public async Task<IActionResult> Insert([FromBody] HoldOrderDetailInsertRequest request)
        {
            var response = await _holdOrderDetailService.InsertAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpPut("EditHoldOrderDetail")]
        public async Task<IActionResult> Update([FromBody] HoldOrderDetailUpdateRequest request)
        {
            var response = await _holdOrderDetailService.UpdateAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("DeleteHoldOrderDetail/{publicId}")]
        public async Task<IActionResult> Delete(Guid publicId)
        {
            var response = await _holdOrderDetailService.DeleteAsync(publicId);
            return StatusCode(response.StatusCode, response);
        }
    }
}
