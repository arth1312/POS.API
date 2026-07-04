using System.Data;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: StaffReportService
    // ==========================================
    public class StaffReportService : IStaffReportService
    {
        private readonly GeneralFunctions _gf;

        public StaffReportService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<StaffReportResponse>> GetStaffReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (fromDate.HasValue)
                    parameters.Add("FromDate", fromDate.Value.ToString("yyyy-MM-dd"));
                if (toDate.HasValue)
                    parameters.Add("ToDate", toDate.Value.ToString("yyyy-MM-dd"));

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Staff_Report", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<StaffReportResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns 6 result sets:
                // [0] = Cashier Performance
                // [1] = Waiter Performance
                // [2] = Staff Sales
                // [3] = Shift Summary
                // [4] = Attendance Summary
                // [5] = Status Result

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (!statusTable.Columns.Contains("StatusCode") || statusTable.Rows.Count == 0)
                    return new ApiResponse<StaffReportResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };

                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<StaffReportResponse>.FromSP(null, statusCode, message);

                var result = new StaffReportResponse();

                // [0] Cashier Performance
                if (ds.Tables.Count > 0)
                    result.CashierPerformance = DataRowToObject.CreateListFromTable<StaffCashierPerformanceResponse>(ds.Tables[0]);

                // [1] Waiter Performance
                if (ds.Tables.Count > 1)
                    result.WaiterPerformance = DataRowToObject.CreateListFromTable<StaffWaiterPerformanceResponse>(ds.Tables[1]);

                // [2] Staff Sales
                if (ds.Tables.Count > 2)
                    result.StaffSales = DataRowToObject.CreateListFromTable<StaffSalesResponse>(ds.Tables[2]);

                // [3] Shift Summary
                if (ds.Tables.Count > 3)
                    result.ShiftSummary = DataRowToObject.CreateListFromTable<StaffShiftSummaryResponse>(ds.Tables[3]);

                // [4] Attendance Summary
                if (ds.Tables.Count > 4)
                    result.AttendanceSummary = DataRowToObject.CreateListFromTable<StaffAttendanceSummaryResponse>(ds.Tables[4]);

                return ApiResponse<StaffReportResponse>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<StaffReportResponse>
                {
                    Success = false,
                    Message = "Error generating staff report",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
