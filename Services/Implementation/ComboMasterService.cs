using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: ComboMasterService
    // ==========================================
    public class ComboMasterService : IComboMasterService
    {
        private readonly GeneralFunctions _gf;

        public ComboMasterService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<ComboMasterResponse>> GetByIdAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicID", publicId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetComboMaster", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<ComboMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    ComboMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<ComboMasterResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<ComboMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<ComboMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ComboMasterResponse>
                {
                    Success = false,
                    Message = "Error fetching ComboMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<ComboMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20)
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllComboMaster", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<ComboMasterResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns either: data rows (success — TotalCount column embedded), or a single error row (StatusCode/StatusMessage from CATCH).
                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<ComboMasterResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<ComboMasterResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;
                    return ApiResponse<List<ComboMasterResponse>>.FromSP(items, 200, "ComboMaster list retrieved successfully.", totalCount);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<ComboMasterResponse>>
                {
                    Success = false,
                    Message = "Error fetching ComboMaster list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<ComboMasterResponse>> InsertAsync(ComboMasterInsertRequest request)
        {
            try
            {
                // Process Base64 files (JSON)
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "ComboMaster");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Combo_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.ComboMaster.ProductImage = newName; // Save filename in database
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.ComboMaster, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicID", Guid.Empty.ToString() },
                    { "HeaderJson", headerJson }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertComboMaster", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<ComboMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    ComboMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<ComboMasterResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<ComboMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<ComboMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ComboMasterResponse>
                {
                    Success = false,
                    Message = "Error saving ComboMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<ComboMasterResponse>> UpdateAsync(ComboMasterUpdateRequest request)
        {
            try
            {
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "ComboMaster");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Combo_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.ComboMaster.ProductImage = newName;
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.ComboMaster, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicID", request.PublicId.ToString() },
                    { "HeaderJson", headerJson }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateComboMaster", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<ComboMasterResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    ComboMasterResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<ComboMasterResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<ComboMasterResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<ComboMasterResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<ComboMasterResponse>
                {
                    Success = false,
                    Message = "Error updating ComboMaster",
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
                    { "PublicID", publicId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteComboMaster", parameters);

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
                    Message = "Error deleting ComboMaster",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> UpdateStockAfterOrderAsync(ComboStockUpdateRequest request)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "ComboId", request.ComboId.ToString() },
                    { "Quantity", request.Quantity.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateStockAfterComboOrder", parameters);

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
                    Message = "Error updating Combo Stock",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}
