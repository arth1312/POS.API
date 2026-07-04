using POS.Models;
using POS.Models.FeedbackModel;

namespace POS.API.Services.Interfaces
{
    public interface IFeedbackService
    {
        Task<ApiResponse<FeedbackResponse>> InsertFeedbackAsync(FeedbackRequest request);
        Task<ApiResponse<List<FeedbackResponse>>> GetAllFeedbackAsync(int pageNumber = 1, int pageSize = 10);
        Task<ApiResponse<List<FeedbackResponse>>> GetFeedbackByCustomerAsync(int customerId);
        Task<ApiResponse<FeedbackSummaryResponse>> GetFeedbackSummaryAsync();
        Task<ApiResponse<List<FeedbackResponse>>> GetTopPositiveReviewsAsync();
        Task<ApiResponse<object>> DeleteFeedbackAsync(long feedbackId);
    }
}
