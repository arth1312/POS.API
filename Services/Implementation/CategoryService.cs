using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: CategoryService
    // ==========================================
    public class CategoryService : ICategoryService
    {
        private readonly GeneralFunctions _gf;

        public CategoryService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<CategoryResponse>> GetByIdAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetCategory", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<CategoryResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    CategoryResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<CategoryResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<CategoryResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<CategoryResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryResponse>
                {
                    Success = false,
                    Message = "Error fetching Category",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<CategoryResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20)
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllCategory", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<CategoryResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns either: data rows (success — TotalCount column embedded), or a single error row (StatusCode/StatusMessage from CATCH).
                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<CategoryResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<CategoryResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;
                    return ApiResponse<List<CategoryResponse>>.FromSP(items, 200, "Category list retrieved successfully.", totalCount);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<CategoryResponse>>
                {
                    Success = false,
                    Message = "Error fetching Category list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<CategoryResponse>> InsertAsync(CategoryInsertRequest request)
        {
            try
            {
                // Process Base64 files (JSON)
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Category");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Category_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.Category.CategoryIcon = newName; // Save filename in database
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.Category, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", Guid.Empty.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertCategory", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<CategoryResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    CategoryResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<CategoryResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<CategoryResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<CategoryResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryResponse>
                {
                    Success = false,
                    Message = "Error saving Category",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<CategoryResponse>> UpdateAsync(CategoryUpdateRequest request)
        {
            try
            {
                // Process Base64 files (JSON)
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Category");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Category_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.Category.CategoryIcon = newName;
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.Category, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateCategory", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<CategoryResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    CategoryResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<CategoryResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<CategoryResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<CategoryResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<CategoryResponse>
                {
                    Success = false,
                    Message = "Error saving Category",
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteCategory", parameters);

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
                    Message = "Error deleting Category",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

    }

}