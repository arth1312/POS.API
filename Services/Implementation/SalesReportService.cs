using System.Data;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: SalesReportService
    // ==========================================
    public class SalesReportService : ISalesReportService
    {
        private readonly GeneralFunctions _gf;

        public SalesReportService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<SalesReportResponse>> GetSalesReportAsync(DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (fromDate.HasValue)
                    parameters.Add("FromDate", fromDate.Value.ToString("yyyy-MM-dd"));
                if (toDate.HasValue)
                    parameters.Add("ToDate", toDate.Value.ToString("yyyy-MM-dd"));

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Sales_Report", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<SalesReportResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns 8 result sets:
                // [0] = Daily Sales
                // [1] = Monthly Sales
                // [2] = Yearly Sales
                // [3] = Tax & Discount Summary
                // [4] = Payment Method Summary
                // [5] = Cancelled Orders
                // [6] = Profit Margin
                // [7] = Status Result

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (!statusTable.Columns.Contains("StatusCode") || statusTable.Rows.Count == 0)
                    return new ApiResponse<SalesReportResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };

                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<SalesReportResponse>.FromSP(null, statusCode, message);

                var result = new SalesReportResponse();

                // [0] Daily Sales
                if (ds.Tables.Count > 0)
                    result.DailySales = DataRowToObject.CreateListFromTable<SalesDailySalesResponse>(ds.Tables[0]);

                // [1] Monthly Sales
                if (ds.Tables.Count > 1)
                    result.MonthlySales = DataRowToObject.CreateListFromTable<SalesMonthlySalesResponse>(ds.Tables[1]);

                // [2] Yearly Sales
                if (ds.Tables.Count > 2)
                    result.YearlySales = DataRowToObject.CreateListFromTable<SalesYearlySalesResponse>(ds.Tables[2]);

                // [3] Tax & Discount Summary
                if (ds.Tables.Count > 3 && ds.Tables[3].Rows.Count > 0)
                    result.TaxDiscountSummary = DataRowToObject.CreateItemFromRow<SalesTaxDiscountResponse>(ds.Tables[3].Rows[0]);

                // [4] Payment Method Summary
                if (ds.Tables.Count > 4)
                    result.PaymentMethodSummary = DataRowToObject.CreateListFromTable<SalesPaymentMethodResponse>(ds.Tables[4]);

                // [5] Cancelled Orders
                if (ds.Tables.Count > 5 && ds.Tables[5].Rows.Count > 0)
                    result.CancelledOrders = DataRowToObject.CreateItemFromRow<SalesCancelledOrdersResponse>(ds.Tables[5].Rows[0]);

                // [6] Profit Margin
                if (ds.Tables.Count > 6 && ds.Tables[6].Rows.Count > 0)
                    result.ProfitMargin = DataRowToObject.CreateItemFromRow<SalesProfitMarginResponse>(ds.Tables[6].Rows[0]);

                return ApiResponse<SalesReportResponse>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<SalesReportResponse>
                {
                    Success = false,
                    Message = "Error generating sales report",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
