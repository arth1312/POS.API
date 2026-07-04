using System.Data;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: DashboardReportService
    // ==========================================
    public class DashboardReportService : IDashboardReportService
    {
        private readonly GeneralFunctions _gf;

        public DashboardReportService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<DashboardReportResponse>> GetDashboardReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (fromDate.HasValue)
                    parameters.Add("FromDate", fromDate.Value.ToString("yyyy-MM-dd"));
                if (toDate.HasValue)
                    parameters.Add("ToDate", toDate.Value.ToString("yyyy-MM-dd"));

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Dashboard_Report", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<DashboardReportResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns 6 result sets:
                // [0] = KPI Cards
                // [1] = Top Selling Items
                // [2] = Daily Sales Chart
                // [3] = Order Status Summary
                // [4] = Payment Status Summary
                // [5] = Status Result (StatusCode / StatusMessage)

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (!statusTable.Columns.Contains("StatusCode") || statusTable.Rows.Count == 0)
                    return new ApiResponse<DashboardReportResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };

                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<DashboardReportResponse>.FromSP(null, statusCode, message);

                var result = new DashboardReportResponse();

                // [0] KPI Cards
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    result.KpiCards = DataRowToObject.CreateItemFromRow<DashboardKpiResponse>(ds.Tables[0].Rows[0]);

                // [1] Top Selling Items
                if (ds.Tables.Count > 1)
                    result.TopSellingItems = DataRowToObject.CreateListFromTable<DashboardTopItemResponse>(ds.Tables[1]);

                // [2] Daily Sales Chart
                if (ds.Tables.Count > 2)
                    result.DailySalesChart = DataRowToObject.CreateListFromTable<DashboardDailySalesResponse>(ds.Tables[2]);

                // [3] Order Status Summary
                if (ds.Tables.Count > 3)
                    result.OrderStatusSummary = DataRowToObject.CreateListFromTable<DashboardOrderStatusResponse>(ds.Tables[3]);

                // [4] Payment Status Summary
                if (ds.Tables.Count > 4)
                    result.PaymentStatusSummary = DataRowToObject.CreateListFromTable<DashboardPaymentStatusResponse>(ds.Tables[4]);

                return ApiResponse<DashboardReportResponse>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<DashboardReportResponse>
                {
                    Success = false,
                    Message = "Error generating dashboard report",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
