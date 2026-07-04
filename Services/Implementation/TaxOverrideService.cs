using System.Data;
using System.Text.Json;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: TaxOverrideService
    // ==========================================
    public class TaxOverrideService : ITaxOverrideService
    {
        private readonly GeneralFunctions _gf;

        public TaxOverrideService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        // ─── Get Override Logs ────────────────────────────────────────
        public async Task<ApiResponse<List<TaxOverrideLogResponse>>> GetOverrideLogsAsync(int? orderId = null)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (orderId.HasValue)
                    parameters.Add("OrderId", orderId.Value.ToString());

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetTaxOverrideLogs", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<TaxOverrideLogResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    List<TaxOverrideLogResponse> data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateListFromTable<TaxOverrideLogResponse>(ds.Tables[0]);
                    }

                    return ApiResponse<List<TaxOverrideLogResponse>>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<List<TaxOverrideLogResponse>> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<TaxOverrideLogResponse>>
                {
                    Success = false,
                    Message = "Error fetching Tax Override Logs",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        // ─── Insert Override Log ──────────────────────────────────────
        public async Task<ApiResponse<object>> InsertOverrideLogAsync(TaxOverrideInsertRequest request)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId",   Guid.Empty.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertTaxOverrideLog", parameters);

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
                    Message = "Error saving Tax Override Log",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        // ─── Verify Manager PIN ───────────────────────────────────────
        public async Task<ApiResponse<VerifyPinResponse>> VerifyManagerPinAsync(string pin)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "Pin", pin }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_VerifyManagerPin", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<VerifyPinResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    VerifyPinResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<VerifyPinResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<VerifyPinResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<VerifyPinResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<VerifyPinResponse>
                {
                    Success = false,
                    Message = "Error verifying Manager PIN",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

    }

}
