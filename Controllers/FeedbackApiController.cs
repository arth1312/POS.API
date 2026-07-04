using Microsoft.AspNetCore.Mvc;
using POS.Models.FeedbackModel;
using POS.API.Services.Interfaces;

namespace POS.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeedbackApiController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;

        public FeedbackApiController(IFeedbackService feedbackService)
        {
            _feedbackService = feedbackService;
        }

        [HttpPost("InsertFeedback")]
        public async Task<IActionResult> InsertFeedback([FromBody] FeedbackRequest request)
        {
            var response = await _feedbackService.InsertFeedbackAsync(request);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetAllFeedback")]
        public async Task<IActionResult> GetAllFeedback([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var response = await _feedbackService.GetAllFeedbackAsync(pageNumber, pageSize);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetFeedbackByCustomer/{customerId}")]
        public async Task<IActionResult> GetFeedbackByCustomer(int customerId)
        {
            var response = await _feedbackService.GetFeedbackByCustomerAsync(customerId);
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetFeedbackSummary")]
        public async Task<IActionResult> GetFeedbackSummary()
        {
            var response = await _feedbackService.GetFeedbackSummaryAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpGet("GetTopPositiveReviews")]
        public async Task<IActionResult> GetTopPositiveReviews()
        {
            var response = await _feedbackService.GetTopPositiveReviewsAsync();
            return StatusCode(response.StatusCode, response);
        }

        [HttpDelete("DeleteFeedback/{feedbackId}")]
        public async Task<IActionResult> DeleteFeedback(long feedbackId)
        {
            var response = await _feedbackService.DeleteFeedbackAsync(feedbackId);
            return StatusCode(response.StatusCode, response);
        }
    }
}
