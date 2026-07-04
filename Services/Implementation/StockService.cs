using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    public class StockService : IStockService
    {
        private readonly GeneralFunctions _gf;

        public StockService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<object>> UpdateStockAsync(UpdateStockRequest request)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (request.ProductID.HasValue)
                {
                    parameters.Add("ProductID", request.ProductID.Value.ToString());
                }
                if (request.RawMaterialID.HasValue)
                {
                    parameters.Add("RawMaterialID", request.RawMaterialID.Value.ToString());
                }
                parameters.Add("Quantity", request.Quantity.ToString());
                parameters.Add("TransactionType", request.TransactionType ?? "");

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Inventory_Stock", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    object data = null;
                    if ((statusCode == 1 || statusCode == 200) && ds.Tables[0].Rows.Count > 0 && ds.Tables.Count > 1)
                    {
                        data = DataRowToObject.CreateItemFromRow<object>(ds.Tables[0].Rows[0]);
                    }

                    if (statusCode == 1 || statusCode == 200) // 1 or 200 is success according to USP
                    {
                         return ApiResponse<object>.FromSP(data, 200, message);
                    }
                    else
                    {
                         return ApiResponse<object>.FromSP(data, 400, message);
                    }
                }
                else
                {
                    return new ApiResponse<object> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }

        public async Task<ApiResponse<object>> RunProductionAsync(ProductionRequest request)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "FinishProductId", request.FinishProductId.ToString() },
                    { "Quantity", request.Quantity.ToString() },
                    { "CreatedBy", request.CreatedBy ?? "System" }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Production", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    if (statusCode == 1 || statusCode == 200)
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
                return new ApiResponse<object> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }

        public async Task<ApiResponse<object>> GetStockCheckAsync()
        {
            try
            {
                var ds = await _gf.GetDataSetFromParamsAsync("USP_StockCheck", new Dictionary<string, object>());

                if (ds == null || ds.Tables.Count < 6)
                {
                    return new ApiResponse<object> { Success = false, Message = "Failed to load stock diagnostics from database", StatusCode = 500 };
                }

                // Helper to convert DataTable to list of dictionaries
                Func<DataTable, List<Dictionary<string, object>>> tableToDictList = (table) =>
                {
                    var list = new List<Dictionary<string, object>>();
                    foreach (DataRow row in table.Rows)
                    {
                        var dict = new Dictionary<string, object>();
                        foreach (DataColumn col in table.Columns)
                        {
                            dict[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                        }
                        list.Add(dict);
                    }
                    return list;
                };

                var result = new
                {
                    NameMatches = tableToDictList(ds.Tables[0]),
                    ProductStocks = tableToDictList(ds.Tables[1]),
                    MenuItemStocks = tableToDictList(ds.Tables[2]),
                    RecipeChecks = tableToDictList(ds.Tables[3]),
                    RecipeDetails = tableToDictList(ds.Tables[4]),
                    InventorySyncs = tableToDictList(ds.Tables[5])
                };

                return ApiResponse<object>.Ok(result, "Stock check run successfully");
            }
            catch (Exception ex)
            {
                return new ApiResponse<object> { Success = false, Message = ex.Message, StatusCode = 500 };
            }
        }
    }
}
