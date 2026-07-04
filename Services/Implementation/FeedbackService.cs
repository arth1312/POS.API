using POS.Helpers;
using POS.Models;
using POS.Models.FeedbackModel;
using POS.API.Services.Interfaces;
using System.Text.Json;
using System.Data;

namespace POS.API.Services.Implementation
{
    public class FeedbackService : IFeedbackService
    {
        private readonly GeneralFunctions _gf;

        public FeedbackService(GeneralFunctions gf)
        {
            _gf = gf;
        }

        public async Task<ApiResponse<FeedbackResponse>> InsertFeedbackAsync(FeedbackRequest request)
        {
            try
            {
                var json = JsonSerializer.Serialize(new[] { request });
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", Guid.Empty.ToString() },
                    { "HeaderJson", json }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertFeedback", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<FeedbackResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                var table = ds.Tables[0];
                if (table.Columns.Contains("StatusCode") && table.Rows.Count > 0)
                {
                    var row = table.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    if (statusCode == 201 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        var dataRow = ds.Tables[1].Rows[0];
                        var response = DataRowToObject.CreateItemFromRow<FeedbackResponse>(dataRow);
                        return ApiResponse<FeedbackResponse>.Created(response, message);
                    }
                    else if (statusCode == 409)
                    {
                        return ApiResponse<FeedbackResponse>.SuccessResult(null, message, 409);
                    }
                    return new ApiResponse<FeedbackResponse> { Success = false, Message = message, StatusCode = statusCode };
                }

                return new ApiResponse<FeedbackResponse> { Success = false, Message = "Unknown error occurred", StatusCode = 500 };
            }
            catch (Exception ex)
            {
                return new ApiResponse<FeedbackResponse> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }

        public async Task<ApiResponse<List<FeedbackResponse>>> GetAllFeedbackAsync(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PageNumber", pageNumber.ToString() },
                    { "PageSize", pageSize.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllFeedback", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<FeedbackResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    if (statusCode == 200 && ds.Tables.Count >= 3)
                    {
                        var data = DataRowToObject.CreateListFromTable<FeedbackResponse>(ds.Tables[0]);
                        int totalCount = Convert.ToInt32(ds.Tables[1].Rows[0]["TotalRecords"]);
                        return ApiResponse<List<FeedbackResponse>>.FromSP(data, statusCode, message, totalCount);
                    }
                    
                    return new ApiResponse<List<FeedbackResponse>> { Success = false, Message = message, StatusCode = statusCode };
                }

                return new ApiResponse<List<FeedbackResponse>> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<FeedbackResponse>> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }

        public async Task<ApiResponse<List<FeedbackResponse>>> GetFeedbackByCustomerAsync(int customerId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "CustomerId", customerId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetFeedbackByCustomer", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return ApiResponse<List<FeedbackResponse>>.Ok(new List<FeedbackResponse>());

                var result = DataRowToObject.CreateListFromTable<FeedbackResponse>(ds.Tables[0]);
                return ApiResponse<List<FeedbackResponse>>.Ok(result);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<FeedbackResponse>> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }

        public async Task<ApiResponse<FeedbackSummaryResponse>> GetFeedbackSummaryAsync()
        {
            try
            {
                var ds = await _gf.GetDataSetFromParamsAsync("USP_FeedbackSummary", new Dictionary<string, string>());

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return ApiResponse<FeedbackSummaryResponse>.Ok(new FeedbackSummaryResponse());

                var result = DataRowToObject.CreateItemFromRow<FeedbackSummaryResponse>(ds.Tables[0].Rows[0]);
                return ApiResponse<FeedbackSummaryResponse>.Ok(result);
            }
            catch (Exception ex)
            {
                return new ApiResponse<FeedbackSummaryResponse> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }

        public async Task<ApiResponse<List<FeedbackResponse>>> GetTopPositiveReviewsAsync()
        {
            try
            {
                var ds = await _gf.GetDataSetFromParamsAsync("USP_TopPositiveReviews", new Dictionary<string, string>());

                if (ds == null || ds.Tables.Count == 0)
                    return ApiResponse<List<FeedbackResponse>>.Ok(new List<FeedbackResponse>());

                var result = DataRowToObject.CreateListFromTable<FeedbackResponse>(ds.Tables[0]);
                return ApiResponse<List<FeedbackResponse>>.Ok(result);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<FeedbackResponse>> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }

        public async Task<ApiResponse<object>> DeleteFeedbackAsync(long feedbackId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "FeedbackId", feedbackId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteFeedback", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                var row = ds.Tables[0].Rows[0];
                int statusCode = Convert.ToInt32(row["StatusCode"]);
                string message = row["StatusMessage"]?.ToString() ?? "";

                if (statusCode == 200)
                {
                    return ApiResponse<object>.Ok(null, message);
                }

                return new ApiResponse<object> { Success = false, Message = message, StatusCode = statusCode };
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }
    }
}
