using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: TableMasterService
    // ==========================================
    public class TableMasterService : ITableMasterService
    {
        private readonly GeneralFunctions _gf;

        public TableMasterService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<TableMasterResponse>> GetByIdAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetTableMaster", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<TableMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    TableMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<TableMasterResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<TableMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<TableMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<TableMasterResponse>
                {
                    Success = false,
                    Message = "Error fetching TableMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<TableMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20)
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllTableMaster", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<TableMasterResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns either: data rows (success — TotalCount column embedded), or a single error row (StatusCode/StatusMessage from CATCH).
                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<TableMasterResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<TableMasterResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;
                    return ApiResponse<List<TableMasterResponse>>.FromSP(items, 200, "TableMaster list retrieved successfully.", totalCount);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<TableMasterResponse>>
                {
                    Success = false,
                    Message = "Error fetching TableMaster list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<TableMasterResponse>> InsertAsync(TableMasterInsertRequest request)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.TableMaster, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", Guid.Empty.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertTableMaster", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<TableMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    TableMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<TableMasterResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<TableMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<TableMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<TableMasterResponse>
                {
                    Success = false,
                    Message = "Error saving TableMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<TableMasterResponse>> UpdateAsync(TableMasterUpdateRequest request)
        {
            try
            {
                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.TableMaster, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateTableMaster", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<TableMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    TableMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<TableMasterResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<TableMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<TableMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<TableMasterResponse>
                {
                    Success = false,
                    Message = "Error saving TableMaster",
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteTableMaster", parameters);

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
                    Message = "Error deleting TableMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

    }

}