using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
using POS.Helpers; // GeneralFunctions, DataRowToObject
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    public class HoldOrderDetailService : IHoldOrderDetailService
    {
        private readonly GeneralFunctions _gf;

        public HoldOrderDetailService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<HoldOrderDetailResponse>> GetByIdAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetHoldOrderDetail", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<HoldOrderDetailResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    HoldOrderDetailResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<HoldOrderDetailResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<HoldOrderDetailResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<HoldOrderDetailResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<HoldOrderDetailResponse>
                {
                    Success = false,
                    Message = "Error fetching HoldOrderDetail",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<HoldOrderDetailResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20)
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllHoldOrderDetail", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<HoldOrderDetailResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<HoldOrderDetailResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<HoldOrderDetailResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;
                    return ApiResponse<List<HoldOrderDetailResponse>>.FromSP(items, 200, "HoldOrderDetail list retrieved successfully.", totalCount);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<HoldOrderDetailResponse>>
                {
                    Success = false,
                    Message = "Error fetching HoldOrderDetail list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<HoldOrderDetailResponse>> InsertAsync(HoldOrderDetailInsertRequest request)
        {
            try
            {
                if (request.HoldOrderDetail != null && request.HoldOrderDetail.PublicId == Guid.Empty)
                {
                    request.HoldOrderDetail.PublicId = Guid.NewGuid();
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.HoldOrderDetail, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.HoldOrderDetail.PublicId.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertHoldOrderDetail", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<HoldOrderDetailResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                bool hasStatus = false;
                int statusCode = 500;
                string message = "";
                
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
                            return new ApiResponse<HoldOrderDetailResponse> { Success = false, Message = table.Rows[0]["StatusMessage"]?.ToString() ?? "SQL Error", StatusCode = code };
                        }
                    }
                }

                if (hasStatus)
                {
                    HoldOrderDetailResponse data = null;
                    foreach (DataTable table in ds.Tables)
                    {
                        if (table.Columns.Contains("HoldOrderDetailId") && table.Rows.Count > 0)
                        {
                            data = DataRowToObject.CreateItemFromRow<HoldOrderDetailResponse>(table.Rows[0]);
                            break;
                        }
                    }

                    return ApiResponse<HoldOrderDetailResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<HoldOrderDetailResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<HoldOrderDetailResponse>
                {
                    Success = false,
                    Message = "Error saving HoldOrderDetail",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<HoldOrderDetailResponse>> UpdateAsync(HoldOrderDetailUpdateRequest request)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.HoldOrderDetail, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateHoldOrderDetail", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<HoldOrderDetailResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    HoldOrderDetailResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<HoldOrderDetailResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<HoldOrderDetailResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<HoldOrderDetailResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<HoldOrderDetailResponse>
                {
                    Success = false,
                    Message = "Error saving HoldOrderDetail",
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteHoldOrderDetail", parameters);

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
                    Message = "Error deleting HoldOrderDetail",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
