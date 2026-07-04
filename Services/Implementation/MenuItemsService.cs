using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: MenuItemsService
    // ==========================================
    public class MenuItemsService : IMenuItemsService
    {
        private readonly GeneralFunctions _gf;

        public MenuItemsService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<MenuItemsResponse>> GetByIdAsync(Guid publicId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetMenuItems", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<MenuItemsResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    MenuItemsResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<MenuItemsResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<MenuItemsResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<MenuItemsResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<MenuItemsResponse>
                {
                    Success = false,
                    Message = "Error fetching MenuItems",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<MenuItemsResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20, string? categoryName = null, string? menuName = null)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "SearchText", searchText ?? "" },
                    { "PageNumber", pageNumber.ToString() },
                    { "PageSize", pageSize.ToString() },
                    { "CategoryName", categoryName ?? "All" },
                    { "MenuName", menuName ?? "All" }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllMenuItems", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<MenuItemsResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns either: data rows (success — TotalCount column embedded), or a single error row (StatusCode/StatusMessage from CATCH).
                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<MenuItemsResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<MenuItemsResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;
                    return ApiResponse<List<MenuItemsResponse>>.FromSP(items, 200, "MenuItems list retrieved successfully.", totalCount);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<MenuItemsResponse>>
                {
                    Success = false,
                    Message = "Error fetching MenuItems list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<MenuItemsResponse>> InsertAsync(MenuItemsInsertRequest request)
        {
            try
            {
                // Process Base64 files (JSON)
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "MenuItems");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"MenuItem_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.MenuItems.ProductImage = newName; // Save filename in database
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.MenuItems, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", Guid.Empty.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertMenuItems", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<MenuItemsResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    MenuItemsResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<MenuItemsResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<MenuItemsResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<MenuItemsResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<MenuItemsResponse>
                {
                    Success = false,
                    Message = "Error saving MenuItems",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<MenuItemsResponse>> UpdateAsync(MenuItemsUpdateRequest request)
        {
            try
            {
                // Process Base64 files (JSON)
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "MenuItems");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"MenuItem_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.MenuItems.ProductImage = newName;
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.MenuItems, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateMenuItems", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<MenuItemsResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    MenuItemsResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<MenuItemsResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<MenuItemsResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<MenuItemsResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<MenuItemsResponse>
                {
                    Success = false,
                    Message = "Error saving MenuItems",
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteMenuItems", parameters);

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
                    Message = "Error deleting MenuItems",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> BulkDeleteAsync(BulkDeleteRequest request)
        {
            try
            {
                if (request == null || request.PublicIds == null || request.PublicIds.Count == 0)
                    return new ApiResponse<object> { Success = false, Message = "Public IDs are required", StatusCode = 400 };

                // Create JSON array like [{"PublicId":"guid1"},{"PublicId":"guid2"}]
                var publicIdsList = request.PublicIds.Select(id => new { PublicId = id }).ToList();
                var publicIdsJson = JsonSerializer.Serialize(publicIdsList);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicIdsJson", publicIdsJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_MenuItems_BulkDelete", parameters);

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
                    Message = "Error bulk deleting MenuItems",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

    }

}