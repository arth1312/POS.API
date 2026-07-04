using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    public class WasteManagementService : IWasteManagementService
    {
        private readonly GeneralFunctions _gf;

        public WasteManagementService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<object>> ManageWasteAsync(WasteManagementRequest request)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_ManageWaste", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                var table = ds.Tables[0];
                if (table.Columns.Contains("StatusCode") && table.Rows.Count > 0)
                {
                    var row = table.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    if (statusCode == 1) // 1 is success according to USP
                    {
                         return ApiResponse<object>.FromSP(null, 200, message);
                    }
                    else
                    {
                         return ApiResponse<object>.FromSP(null, 400, message);
                    }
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
                    Message = "Error managing waste",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<WasteManagementResponse>>> GetWasteReportAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                
                if (fromDate.HasValue) parameters.Add("FromDate", fromDate.Value.ToString("yyyy-MM-dd"));
                if (toDate.HasValue) parameters.Add("ToDate", toDate.Value.ToString("yyyy-MM-dd"));

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetWasteReport", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<WasteManagementResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var table = ds.Tables[0];
                var isErrorShape = table.Columns.Contains("StatusCode") && !table.Columns.Contains("WasteId");
                
                if (isErrorShape && table.Rows.Count > 0)
                {
                    var row = table.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<WasteManagementResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<WasteManagementResponse>(table);
                    return ApiResponse<List<WasteManagementResponse>>.FromSP(items, 200, "Waste report retrieved successfully.", items.Count);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<WasteManagementResponse>>
                {
                    Success = false,
                    Message = "Error fetching waste report",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
