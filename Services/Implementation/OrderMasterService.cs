using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: OrderMasterService
    // ==========================================
    public class OrderMasterService : IOrderMasterService
    {
        private readonly GeneralFunctions _gf;

        public OrderMasterService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<OrderMasterResponse>> GetByIdAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetOrderMaster", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<OrderMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    OrderMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<OrderMasterResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<OrderMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<OrderMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderMasterResponse>
                {
                    Success = false,
                    Message = "Error fetching OrderMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<OrderMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                };
                if (!string.IsNullOrEmpty(searchText))
                    parameters.Add("SearchText", searchText);
                parameters.Add("PageNumber", pageNumber.ToString());
                parameters.Add("PageSize", pageSize.ToString());

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllOrderMaster", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<OrderMasterResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns either: data rows (success — TotalCount column embedded), or a single error row (StatusCode/StatusMessage from CATCH).
                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<OrderMasterResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<OrderMasterResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;
                    return ApiResponse<List<OrderMasterResponse>>.FromSP(items, 200, "OrderMaster list retrieved successfully.", totalCount);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<OrderMasterResponse>>
                {
                    Success = false,
                    Message = "Error fetching OrderMaster list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<OrderMasterResponse>> InsertAsync(OrderMasterInsertRequest request)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.OrderMaster, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", Guid.Empty.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertOrderMaster", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<OrderMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                bool hasStatus = false;
                int statusCode = 500;
                string message = "";
                
                // Find status code from any table that has it (preferring 201)
                foreach (DataTable table in ds.Tables)
                {
                    if (table.Columns.Contains("StatusCode") && table.Rows.Count > 0)
                    {
                        int code = Convert.ToInt32(table.Rows[0]["StatusCode"]);
                        if (code >= 200 && code < 300)
                        {
                            statusCode = code;
                            message = table.Rows[0]["StatusMessage"]?.ToString() ?? "";
                            hasStatus = true;
                        }
                        else
                        {
                            // Return the actual SQL error message
                            return new ApiResponse<OrderMasterResponse> { Success = false, Message = table.Rows[0]["StatusMessage"]?.ToString() ?? "SQL Error", StatusCode = code };
                        }
                    }
                }

                if (hasStatus)
                {
                    OrderMasterResponse data = null;
                    // Find the table that actually has the OrderId (the real data table)
                    foreach (DataTable table in ds.Tables)
                    {
                        if (table.Columns.Contains("OrderId") && table.Rows.Count > 0)
                        {
                            data = DataRowToObject.CreateItemFromRow<OrderMasterResponse>(table.Rows[0]);
                            break;
                        }
                    }

                    return ApiResponse<OrderMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<OrderMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderMasterResponse>
                {
                    Success = false,
                    Message = "Error saving OrderMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<OrderMasterResponse>> UpdateAsync(OrderMasterUpdateRequest request)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.OrderMaster, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateOrderMaster", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<OrderMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    OrderMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<OrderMasterResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<OrderMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<OrderMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderMasterResponse>
                {
                    Success = false,
                    Message = "Error saving OrderMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> UpdateDeliveryStatusAsync(UpdateDeliveryStatusRequest request)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "NewStatus", request.Status },
                    { "UpdatedBy", request.UpdatedBy }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateDeliveryStatus", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    return ApiResponse<object>.FromSP(null, statusCode, message);
                }
                else
                {
                    return new ApiResponse<object> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error updating delivery status",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> DeleteAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteOrderMaster", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    return ApiResponse<object>.FromSP(null, statusCode, message);
                }
                else
                {
                    return new ApiResponse<object> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error deleting OrderMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<OrderTrackerResponse>> GetOrderTrackerAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "OrderPublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetOrderForFeedback", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<OrderTrackerResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[0];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    OrderTrackerResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<OrderTrackerResponse>(ds.Tables[1].Rows[0]);
                    }

                    return ApiResponse<OrderTrackerResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<OrderTrackerResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderTrackerResponse>
                {
                    Success = false,
                    Message = "Error fetching order tracker details",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
        public async Task<ApiResponse<OrderTrackerResponse>> GetByTrackingNumberAsync(string trackingNumber)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "TrackingNumber", trackingNumber },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetOrderByTrackingNumber", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<OrderTrackerResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[0];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    OrderTrackerResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<OrderTrackerResponse>(ds.Tables[1].Rows[0]);
                    }

                    return ApiResponse<OrderTrackerResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<OrderTrackerResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderTrackerResponse>
                {
                    Success = false,
                    Message = "Error fetching order tracker details by tracking number",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}