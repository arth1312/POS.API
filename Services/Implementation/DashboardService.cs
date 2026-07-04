using System.Data;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: DashboardService
    // ==========================================
    public class DashboardService : IDashboardService
    {
        private readonly GeneralFunctions _gf;

        public DashboardService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<DashboardSummaryResponse>> GetDashboardSummaryAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (fromDate.HasValue)
                    parameters.Add("FromDate", fromDate.Value.ToString("yyyy-MM-dd"));
                if (toDate.HasValue)
                    parameters.Add("ToDate", toDate.Value.ToString("yyyy-MM-dd"));

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Dashboard_Summary", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<DashboardSummaryResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (!statusTable.Columns.Contains("StatusCode") || statusTable.Rows.Count == 0)
                    return new ApiResponse<DashboardSummaryResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };

                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<DashboardSummaryResponse>.FromSP(null, statusCode, message);

                var result = new DashboardSummaryResponse();
                if (ds.Tables.Count > 1 && ds.Tables[0].Rows.Count > 0)
                    result = DataRowToObject.CreateItemFromRow<DashboardSummaryResponse>(ds.Tables[0].Rows[0]);

                return ApiResponse<DashboardSummaryResponse>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<DashboardSummaryResponse>
                {
                    Success = false,
                    Message = "Error generating dashboard summary",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<DashboardPopularDishResponse>>> GetDashboardPopularDishesAsync(int topCount)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                parameters.Add("TopCount", topCount.ToString());

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Dashboard_Popular_Dishes", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<DashboardPopularDishResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<List<DashboardPopularDishResponse>>.FromSP(null, statusCode, message);

                var result = new List<DashboardPopularDishResponse>();
                if (ds.Tables.Count > 1)
                    result = DataRowToObject.CreateListFromTable<DashboardPopularDishResponse>(ds.Tables[0]);

                return ApiResponse<List<DashboardPopularDishResponse>>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<DashboardPopularDishResponse>>
                {
                    Success = false,
                    Message = "Error fetching popular dishes",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<DashboardOverviewChartResponse>>> GetDashboardOverviewChartAsync(string viewType)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                parameters.Add("ViewType", viewType);

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Dashboard_Overview_Chart", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<DashboardOverviewChartResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<List<DashboardOverviewChartResponse>>.FromSP(null, statusCode, message);

                var result = new List<DashboardOverviewChartResponse>();
                if (ds.Tables.Count > 1)
                    result = DataRowToObject.CreateListFromTable<DashboardOverviewChartResponse>(ds.Tables[0]);

                return ApiResponse<List<DashboardOverviewChartResponse>>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<DashboardOverviewChartResponse>>
                {
                    Success = false,
                    Message = "Error fetching overview chart",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<DashboardTableStatusResponse>> GetDashboardTableStatusAsync()
        {
            try
            {
                var ds = await _gf.GetDataSetFromParamsAsync("USP_Dashboard_Table_Status", new Dictionary<string, string>());

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<DashboardTableStatusResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<DashboardTableStatusResponse>.FromSP(null, statusCode, message);

                var result = new DashboardTableStatusResponse();

                if (ds.Tables.Count > 1 && ds.Tables[0].Rows.Count > 0)
                    result.OccupiedTables = Convert.ToInt32(ds.Tables[0].Rows[0]["OccupiedTables"]);

                if (ds.Tables.Count > 2 && ds.Tables[1].Rows.Count > 0)
                    result.AvailableTables = Convert.ToInt32(ds.Tables[1].Rows[0]["AvailableTables"]);

                if (ds.Tables.Count > 3 && ds.Tables[2].Rows.Count > 0)
                    result.ReservedTables = Convert.ToInt32(ds.Tables[2].Rows[0]["ReservedTables"]);

                if (ds.Tables.Count > 4)
                    result.TableDetails = DataRowToObject.CreateListFromTable<DashboardTableDetailResponse>(ds.Tables[3]);

                return ApiResponse<DashboardTableStatusResponse>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<DashboardTableStatusResponse>
                {
                    Success = false,
                    Message = "Error fetching table status",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<DashboardInventoryAlertResponse>> GetDashboardInventoryAlertAsync(int lowStockLimit)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                parameters.Add("LowStockLimit", lowStockLimit.ToString());

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Dashboard_Inventory_Alert", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<DashboardInventoryAlertResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<DashboardInventoryAlertResponse>.FromSP(null, statusCode, message);

                var result = new DashboardInventoryAlertResponse();

                if (ds.Tables.Count > 1)
                    result.OutOfStockItems = DataRowToObject.CreateListFromTable<DashboardInventoryItemResponse>(ds.Tables[0]);

                if (ds.Tables.Count > 2)
                    result.LowStockItems = DataRowToObject.CreateListFromTable<DashboardInventoryItemResponse>(ds.Tables[1]);

                if (ds.Tables.Count > 3 && ds.Tables[2].Rows.Count > 0)
                    result.AlertSummary = DataRowToObject.CreateItemFromRow<DashboardInventorySummaryResponse>(ds.Tables[2].Rows[0]);

                return ApiResponse<DashboardInventoryAlertResponse>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<DashboardInventoryAlertResponse>
                {
                    Success = false,
                    Message = "Error fetching inventory alerts",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<DashboardOverviewExportResponse>>> GetDashboardOverviewExportAsync(string filterType)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "FilterType", filterType }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DashboardOverviewExport", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<DashboardOverviewExportResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Handle the validation failure (if any) or normal execution
                // SP returns 1 table (StatusCode, StatusMessage) if invalid
                // Or 2 tables (Data, then StatusCode/StatusMessage) if valid
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                int statusCode = 500;
                string message = "Unknown error";
                
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                    message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";
                }

                if (statusCode != 1)
                {
                    return ApiResponse<List<DashboardOverviewExportResponse>>.FromSP(null, 400, message);
                }

                var resultList = new List<DashboardOverviewExportResponse>();
                if (ds.Tables.Count > 1)
                {
                    resultList = DataRowToObject.CreateListFromTable<DashboardOverviewExportResponse>(ds.Tables[0]);
                }

                return ApiResponse<List<DashboardOverviewExportResponse>>.FromSP(resultList, 200, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<DashboardOverviewExportResponse>>
                {
                    Success = false,
                    Message = "Error fetching overview export",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
