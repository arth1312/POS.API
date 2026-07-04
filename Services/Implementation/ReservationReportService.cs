using System.Data;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: ReservationReportService
    // ==========================================
    public class ReservationReportService : IReservationReportService
    {
        private readonly GeneralFunctions _gf;

        public ReservationReportService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<ReservationReportResponse>> GetReservationReportAsync(DateTime? fromDate, DateTime? toDate, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PageNumber", pageNumber.ToString() },
                    { "PageSize", pageSize.ToString() }
                };
                if (fromDate.HasValue)
                    parameters.Add("FromDate", fromDate.Value.ToString("yyyy-MM-dd"));
                if (toDate.HasValue)
                    parameters.Add("ToDate", toDate.Value.ToString("yyyy-MM-dd"));

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Reservation_Report", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<ReservationReportResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns 7 result sets:
                // [0] = Reservation Status Summary
                // [1] = Reservation List
                // [2] = Total Records (Pagination)
                // [3] = Table Usage
                // [4] = Peak Hours
                // [5] = Customer Visits
                // [6] = Status Result

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (!statusTable.Columns.Contains("StatusCode") || statusTable.Rows.Count == 0)
                    return new ApiResponse<ReservationReportResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };

                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<ReservationReportResponse>.FromSP(null, statusCode, message);

                var result = new ReservationReportResponse();

                // [0] Reservation Status Summary
                if (ds.Tables.Count > 0)
                    result.StatusSummary = DataRowToObject.CreateListFromTable<ReservationStatusSummaryResponse>(ds.Tables[0]);

                // [1] Reservation List
                if (ds.Tables.Count > 1)
                    result.ReservationList = DataRowToObject.CreateListFromTable<ReservationListResponse>(ds.Tables[1]);

                // [2] Total Records
                int totalRecords = 0;
                if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
                {
                    totalRecords = Convert.ToInt32(ds.Tables[2].Rows[0]["TotalRecords"]);
                }

                // [3] Table Usage
                if (ds.Tables.Count > 3)
                    result.TableUsage = DataRowToObject.CreateListFromTable<ReservationTableUsageResponse>(ds.Tables[3]);

                // [4] Peak Hours
                if (ds.Tables.Count > 4)
                    result.PeakHours = DataRowToObject.CreateListFromTable<ReservationPeakHourResponse>(ds.Tables[4]);

                // [5] Customer Visits
                if (ds.Tables.Count > 5)
                    result.CustomerVisits = DataRowToObject.CreateListFromTable<ReservationCustomerVisitsResponse>(ds.Tables[5]);

                return ApiResponse<ReservationReportResponse>.FromSP(result, statusCode, message, totalRecords);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReservationReportResponse>
                {
                    Success = false,
                    Message = "Error generating reservation report",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
