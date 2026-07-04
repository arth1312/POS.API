using System.Data;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: InventoryReportService
    // ==========================================
    public class InventoryReportService : IInventoryReportService
    {
        private readonly GeneralFunctions _gf;

        public InventoryReportService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<InventoryReportResponse>> GetInventoryReportAsync()
        {
            try
            {
                var parameters = new Dictionary<string, string>();

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Inventory_Report", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<InventoryReportResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns 7 result sets:
                // [0] = Current Stock
                // [1] = Low Stock
                // [2] = Stock In
                // [3] = Stock Out
                // [4] = Wastage Items
                // [5] = Inventory Valuation
                // [6] = Status Result

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (!statusTable.Columns.Contains("StatusCode") || statusTable.Rows.Count == 0)
                    return new ApiResponse<InventoryReportResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };

                int statusCode = Convert.ToInt32(statusTable.Rows[0]["StatusCode"]);
                string message = statusTable.Rows[0]["StatusMessage"]?.ToString() ?? "";

                if (statusCode < 200 || statusCode >= 300)
                    return ApiResponse<InventoryReportResponse>.FromSP(null, statusCode, message);

                var result = new InventoryReportResponse();

                // [0] Current Stock
                if (ds.Tables.Count > 0)
                    result.CurrentStock = DataRowToObject.CreateListFromTable<InventoryCurrentStockResponse>(ds.Tables[0]);

                // [1] Low Stock
                if (ds.Tables.Count > 1)
                    result.LowStock = DataRowToObject.CreateListFromTable<InventoryLowStockResponse>(ds.Tables[1]);

                // [2] Stock In
                if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
                    result.StockIn = DataRowToObject.CreateItemFromRow<InventoryStockInResponse>(ds.Tables[2].Rows[0]);

                // [3] Stock Out
                if (ds.Tables.Count > 3 && ds.Tables[3].Rows.Count > 0)
                    result.StockOut = DataRowToObject.CreateItemFromRow<InventoryStockOutResponse>(ds.Tables[3].Rows[0]);

                // [4] Wastage Items
                if (ds.Tables.Count > 4)
                    result.WastageItems = DataRowToObject.CreateListFromTable<InventoryWastageResponse>(ds.Tables[4]);

                // [5] Inventory Valuation
                if (ds.Tables.Count > 5 && ds.Tables[5].Rows.Count > 0)
                    result.InventoryValuation = DataRowToObject.CreateItemFromRow<InventoryValuationResponse>(ds.Tables[5].Rows[0]);

                return ApiResponse<InventoryReportResponse>.FromSP(result, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<InventoryReportResponse>
                {
                    Success = false,
                    Message = "Error generating inventory report",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
