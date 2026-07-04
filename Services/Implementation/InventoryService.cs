using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using POS.Helpers; // Corrected namespace
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: InventoryService
    // ==========================================
    public class InventoryService : IInventoryService
    {
        private readonly GeneralFunctions _gf;

        public InventoryService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<InventoryResponse>> GetByIdAsync(Guid publicID)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicID", publicID.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetInventory", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<InventoryResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    InventoryResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<InventoryResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<InventoryResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<InventoryResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<InventoryResponse>
                {
                    Success = false,
                    Message = "Error fetching Inventory",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<InventoryResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20,
            string? status = "All", int? categoryId = null, int? unitId = null, string? stockStatus = null, 
            int? minQuantity = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                
                if (!string.IsNullOrEmpty(searchText)) parameters.Add("SearchText", searchText);
                parameters.Add("PageNumber", pageNumber.ToString());
                parameters.Add("PageSize", pageSize.ToString());
                
                if (!string.IsNullOrEmpty(status)) parameters.Add("Status", status);
                if (categoryId.HasValue) parameters.Add("CategoryId", categoryId.Value.ToString());
                if (unitId.HasValue) parameters.Add("UnitId", unitId.Value.ToString());
                if (!string.IsNullOrEmpty(stockStatus)) parameters.Add("StockStatus", stockStatus);
                if (minQuantity.HasValue) parameters.Add("MinQuantity", minQuantity.Value.ToString());
                if (minPrice.HasValue) parameters.Add("MinPrice", minPrice.Value.ToString());
                if (maxPrice.HasValue) parameters.Add("MaxPrice", maxPrice.Value.ToString());

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetAllInventory", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<InventoryResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns either: data rows (success — TotalCount column embedded), or a single error row (StatusCode/StatusMessage from CATCH).
                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<InventoryResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<InventoryResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;

                    // Read Summary Counts from second table if available
                    object? summary = null;
                    if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        var sRow = ds.Tables[1].Rows[0];
                        summary = new
                        {
                            AllCount = sRow["AllCount"],
                            ActiveCount = sRow["ActiveCount"],
                            InactiveCount = sRow["InactiveCount"],
                            DraftCount = sRow["DraftCount"]
                        };
                    }

                    return ApiResponse<List<InventoryResponse>>.FromSP(items, 200, "Inventory list retrieved successfully.", totalCount, summary);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<InventoryResponse>>
                {
                    Success = false,
                    Message = "Error fetching Inventory list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<InventoryResponse>> InsertAsync(InventoryInsertRequest request, List<IFormFile>? files = null)
        {
            try
            {

                // Process uploaded files
                if (files != null && files.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Inventory");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    request.FileItems = new List<FileItem>();
                    foreach (var file in files)
                    {
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                        if (!allowedExts.Contains(ext))
                            continue;

                        var newName = $"Inventory_{DateTime.Now:yyyyMMdd_HHmmss_fff}{ext}";
                        var filePath = Path.Combine(folderPath, newName);
                        using (var fs = new FileStream(filePath, FileMode.Create))
                            await file.CopyToAsync(fs);

                        request.FileItems.Add(new FileItem
                        {
                            FileName = newName,
                            FileUrl = newName,
                            FileSizeBytes = file.Length,
                            MimeType = file.ContentType,
                            SortOrder = files.IndexOf(file),
                            IsActive = true
                        });
                    }
                }

                // Link the new image to the inventory object before saving
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    request.Inventory.ProductImage = request.FileItems[0].FileName;
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.Inventory, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicID", Guid.Empty.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertInventory", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<InventoryResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    InventoryResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<InventoryResponse>(ds.Tables[1].Rows[0]);
                        if (data != null && request.Inventory.ProductType == "FinishProduct" && request.RecipeJson != null)
                        {
                            try
                            {
                                var rawMaterials = JsonSerializer.Deserialize<List<ProductRecipeItem>>(request.RecipeJson);
                                if (rawMaterials != null)
                                {
                                    var recipeHeaderJson = JsonSerializer.Serialize(rawMaterials, new JsonSerializerOptions { PropertyNamingPolicy = null });
                                    var recipeParams = new Dictionary<string, string>
                                    {
                                        { "FinishProductPublicId", data.PublicId.ToString() },
                                        { "HeaderJson", recipeHeaderJson },
                                        { "CreatedBy", request.Inventory.CreatedBy ?? "Admin" }
                                    };
                                    await _gf.GetDataSetFromParamsAsync("USP_ProductRecipe_Save", recipeParams);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error saving recipe: {ex.Message}");
                            }
                        }
                    }

                    return ApiResponse<InventoryResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<InventoryResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<InventoryResponse>
                {
                    Success = false,
                    Message = "Error saving Inventory",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<InventoryResponse>> UpdateAsync(InventoryUpdateRequest request, List<IFormFile>? files = null)
        {
            try
            {

                // Process uploaded files
                if (files != null && files.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Inventory");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    request.FileItems = new List<FileItem>();
                    foreach (var file in files)
                    {
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                        if (!allowedExts.Contains(ext))
                            continue;

                        var newName = $"Inventory_{DateTime.Now:yyyyMMdd_HHmmss_fff}{ext}";
                        var filePath = Path.Combine(folderPath, newName);
                        using (var fs = new FileStream(filePath, FileMode.Create))
                            await file.CopyToAsync(fs);

                        request.FileItems.Add(new FileItem
                        {
                            FileName = newName,
                            FileUrl = newName,
                            FileSizeBytes = file.Length,
                            MimeType = file.ContentType,
                            SortOrder = files.IndexOf(file),
                            IsActive = true
                        });
                    }
                }

                // Link the new image to the inventory object before saving
                if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    request.Inventory.ProductImage = request.FileItems[0].FileName;
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.Inventory, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicID", request.PublicID.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateInventory", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<InventoryResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    InventoryResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<InventoryResponse>(ds.Tables[1].Rows[0]);
                        if (data != null && request.Inventory.ProductType == "FinishProduct" && request.RecipeJson != null)
                        {
                            try
                            {
                                var rawMaterials = JsonSerializer.Deserialize<List<ProductRecipeItem>>(request.RecipeJson);
                                if (rawMaterials != null)
                                {
                                    var recipeHeaderJson = JsonSerializer.Serialize(rawMaterials, new JsonSerializerOptions { PropertyNamingPolicy = null });
                                    var recipeParams = new Dictionary<string, string>
                                    {
                                        { "FinishProductPublicId", data.PublicId.ToString() },
                                        { "HeaderJson", recipeHeaderJson },
                                        { "CreatedBy", request.Inventory.CreatedBy ?? "Admin" }
                                    };
                                    await _gf.GetDataSetFromParamsAsync("USP_ProductRecipe_Save", recipeParams);
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error saving recipe: {ex.Message}");
                            }
                        }
                    }

                    return ApiResponse<InventoryResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<InventoryResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<InventoryResponse>
                {
                    Success = false,
                    Message = "Error saving Inventory",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<object>> DeleteAsync(Guid publicID)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicID", publicID.ToString() },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteInventory", parameters);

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
                    Message = "Error deleting Inventory",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

    }

}