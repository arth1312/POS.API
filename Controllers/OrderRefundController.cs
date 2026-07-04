using Microsoft.AspNetCore.Mvc;
using POS.Services.Interfaces;
using POS.Models;
using System;
using System.Threading.Tasks;

namespace POS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRefundController : ControllerBase
    {
        private readonly IOrderRefundService _orderRefundService;

        public OrderRefundController(IOrderRefundService orderRefundService)
        {
            _orderRefundService = orderRefundService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateOrderRefund([FromBody] OrderRefundInsertRequest request)
        {
            try
            {
                var refundId = await _orderRefundService.CreateOrderRefund(request);
                return Ok(new { Success = true, Message = "Refund processed successfully.", RefundId = refundId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderRefunds(int orderId)
        {
            try
            {
                var refunds = await _orderRefundService.GetOrderRefunds(orderId);
                return Ok(new { Success = true, Data = refunds });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetOrderRefundList([FromQuery] OrderRefundListRequest request)
        {
            try
            {
                var refunds = await _orderRefundService.GetOrderRefundList(request);
                return Ok(new { Success = true, Data = refunds });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }
}
