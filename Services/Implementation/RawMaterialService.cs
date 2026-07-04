using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: RawMaterialService
    // ==========================================
    public class RawMaterialService : IRawMaterialService
    {
        private readonly GeneralFunctions _gf;

        public RawMaterialService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        // ==========================================
        // Get By Id
        // ==========================================
        public async Task<ApiResponse<RawMaterialResponse>> GetByIdAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_RawMaterial_GetByPublicId", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<RawMaterialResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                var statusTable = ds.Tables[ds.Tables.Count - 1];

                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    RawMaterialResponse data = null;

                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<RawMaterialResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<RawMaterialResponse>.FromSP(data, statusCode, message);
                }

                return new ApiResponse<RawMaterialResponse>
                {
                    Success = false,
                    Message = "Invalid SP response",
                    StatusCode = 500
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<RawMaterialResponse>
                {
                    Success = false,
                    Message = "Error fetching RawMaterial",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        // ==========================================
        // Get All
        // ==========================================
        public async Task<ApiResponse<List<RawMaterialResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "SearchText", searchText ?? "" },
                    { "PageNumber", pageNumber.ToString() },
                    { "PageSize", pageSize.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_RawMaterial_GetAll", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<RawMaterialResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                var t0 = ds.Tables[0];

                bool isError = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");

                if (isError && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    return ApiResponse<List<RawMaterialResponse>>.FromSP(null, statusCode, message);
                }

                var items = DataRowToObject.CreateListFromTable<RawMaterialResponse>(t0);

                int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                    ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                    : items.Count;

                return ApiResponse<List<RawMaterialResponse>>.FromSP(items, 200, "RawMaterial list retrieved successfully", totalCount);
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<RawMaterialResponse>>
                {
                    Success = false,
                    Message = "Error fetching RawMaterial list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        // ==========================================
        // Insert RawMaterial
        // ==========================================
        public async Task<ApiResponse<RawMaterialResponse>> InsertAsync(RawMaterialInsertRequest request)
        {
            try
            {
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "RawMaterial");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);

                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Raw_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);

                            File.WriteAllBytes(filePath, bytes);

                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.RawMaterial.ProductImage = newName;
                        }
                    }
                }

                var headerJson = JsonSerializer.Serialize(request.RawMaterial);

                var parameters = new Dictionary<string, string>
                {
                    { "HeaderJson", headerJson },
                    { "PublicId", Guid.Empty.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_RawMaterial_Insert", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<RawMaterialResponse> { Success = false, Message = "No response", StatusCode = 500 };

                var row = ds.Tables[0].Rows[0];
                int statusCode = Convert.ToInt32(row["StatusCode"]);
                string message = row["StatusMessage"]?.ToString() ?? "";

                return ApiResponse<RawMaterialResponse>.FromSP(null, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RawMaterialResponse>
                {
                    Success = false,
                    Message = "Error inserting RawMaterial",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        // ==========================================
        // Update RawMaterial
        // ==========================================
        public async Task<ApiResponse<RawMaterialResponse>> UpdateAsync(RawMaterialUpdateRequest request)
        {
            try
            {
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "RawMaterial");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);

                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Raw_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);

                            File.WriteAllBytes(filePath, bytes);

                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.RawMaterial.ProductImage = newName;
                        }
                    }
                }

                var headerJson = JsonSerializer.Serialize(request.RawMaterial);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "HeaderJson", headerJson }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_RawMaterial_Update", parameters);

                var row = ds.Tables[0].Rows[0];
                int statusCode = Convert.ToInt32(row["StatusCode"]);
                string message = row["StatusMessage"]?.ToString() ?? "";

                return ApiResponse<RawMaterialResponse>.FromSP(null, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<RawMaterialResponse>
                {
                    Success = false,
                    Message = "Error updating RawMaterial",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        // ==========================================
        // Delete RawMaterial
        // ==========================================
        public async Task<ApiResponse<object>> DeleteAsync(Guid publicId, string updatedBy)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                    { "UpdatedBy", updatedBy }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_RawMaterial_Delete", parameters);

                var row = ds.Tables[0].Rows[0];
                int statusCode = Convert.ToInt32(row["StatusCode"]);
                string message = row["StatusMessage"]?.ToString() ?? "";

                return ApiResponse<object>.FromSP(null, statusCode, message);
            }
            catch (Exception ex)
            {
                return new ApiResponse<object>
                {
                    Success = false,
                    Message = "Error deleting RawMaterial",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }
    }
}