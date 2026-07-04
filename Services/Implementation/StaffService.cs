using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;
using POS.Services.Interfaces;

namespace POS.Services
{
    // ==========================================
    // Service: StaffService
    // ==========================================
    public class StaffService : IStaffService
    {
        private readonly GeneralFunctions _gf;

        public StaffService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<StaffResponse>> GetByIdAsync(Guid publicId, bool includeDropdowns = false)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", publicId.ToString() },
                    { "IncludeDropdowns", includeDropdowns ? "1" : "0" },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetStaff", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<StaffResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status row is the LAST result set (Tables[0] = data, Tables[N-1] = status)
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    StaffResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<StaffResponse>(ds.Tables[0].Rows[0]);

                        // Dropdown tables (only present when includeDropdowns = true). Status table sits at index ds.Tables.Count - 1.
                        if (includeDropdowns && ds.Tables.Count > 2)
                        {
                            if (ds.Tables.Count > 2)
                                data.RolesList = DataRowToObject.CreateListFromTable<RolesDropdown>(ds.Tables[1]);
                        }
                    }

                    return ApiResponse<StaffResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<StaffResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<StaffResponse>
                {
                    Success = false,
                    Message = "Error fetching Staff",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<List<StaffResponse>>> GetAllAsync(string? searchText = null, string? sortBy = "FullName", string? sortOrder = "ASC", int pageNumber = 1, int pageSize = 20)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                };
                if (!string.IsNullOrEmpty(searchText))
                    parameters.Add("SearchText", searchText);
                parameters.Add("SortBy", sortBy ?? "FullName");
                parameters.Add("SortOrder", sortOrder ?? "ASC");
                parameters.Add("PageNumber", pageNumber.ToString());
                parameters.Add("PageSize", pageSize.ToString());

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetStaffSorted", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<List<StaffResponse>> { Success = false, Message = "No response from database", StatusCode = 500 };

                // SP returns either: data rows (success — TotalCount column embedded), or a single error row (StatusCode/StatusMessage from CATCH).
                var t0 = ds.Tables[0];
                bool isErrorShape = t0.Columns.Contains("StatusCode") && !t0.Columns.Contains("TotalCount");
                if (isErrorShape && t0.Rows.Count > 0)
                {
                    var row = t0.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "SP error";
                    return ApiResponse<List<StaffResponse>>.FromSP(null, statusCode, message);
                }
                else
                {
                    var items = DataRowToObject.CreateListFromTable<StaffResponse>(t0);
                    int totalCount = (t0.Columns.Contains("TotalCount") && t0.Rows.Count > 0)
                        ? Convert.ToInt32(t0.Rows[0]["TotalCount"])
                        : items.Count;
                    return ApiResponse<List<StaffResponse>>.FromSP(items, 200, "Staff list retrieved successfully.", totalCount);
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<StaffResponse>>
                {
                    Success = false,
                    Message = "Error fetching Staff list",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<StaffResponse>> InsertAsync(StaffInsertRequest request, List<IFormFile>? files = null)
        {
            try
            {

                // Process uploaded files
                if (files != null && files.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Staff");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    request.FileItems = new List<StaffFileItem>();
                    foreach (var file in files)
                    {
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                        if (!allowedExts.Contains(ext))
                            continue;

                        var newName = $"Staff_{DateTime.Now:yyyyMMdd_HHmmss_fff}{ext}";
                        var filePath = Path.Combine(folderPath, newName);
                        using (var fs = new FileStream(filePath, FileMode.Create))
                            await file.CopyToAsync(fs);

                        request.FileItems.Add(new StaffFileItem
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
                // Process Base64 files (JSON)
                else if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Staff");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Staff_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.Staff.ProfileImage = newName; // Save filename in database
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.Staff, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", Guid.Empty.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_InsertStaff", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<StaffResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    StaffResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<StaffResponse>(ds.Tables[1].Rows[0]);

                        // Auto-create attendance entry
                        try {
                            var attParams = new Dictionary<string, string> {
                                { "PublicId", Guid.Empty.ToString() },
                                { "HeaderJson", JsonSerializer.Serialize(new { 
                                    StaffID = data.StaffID, 
                                    LogDate = DateTime.Now, 
                                    AttendanceStatus = "" 
                                }, jsonOptions) }
                            };
                            await _gf.GetDataSetFromParamsAsync("USP_InsertAttendance", attParams);
                        } catch { /* Suppress */ }
                    }

                    return ApiResponse<StaffResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<StaffResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<StaffResponse>
                {
                    Success = false,
                    Message = "Error saving Staff",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<StaffResponse>> UpdateAsync(StaffUpdateRequest request, List<IFormFile>? files = null)
        {
            try
            {

                // Process uploaded files
                if (files != null && files.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Staff");
                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    request.FileItems = new List<StaffFileItem>();
                    foreach (var file in files)
                    {
                        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
                        var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                        if (!allowedExts.Contains(ext))
                            continue;

                        var newName = $"Staff_{DateTime.Now:yyyyMMdd_HHmmss_fff}{ext}";
                        var filePath = Path.Combine(folderPath, newName);
                        using (var fs = new FileStream(filePath, FileMode.Create))
                            await file.CopyToAsync(fs);

                        request.FileItems.Add(new StaffFileItem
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
                // Process Base64 files (JSON)
                else if (request.FileItems != null && request.FileItems.Count > 0)
                {
                    var folderPath = Path.Combine("wwwroot/uploads", "Staff");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    foreach (var item in request.FileItems)
                    {
                        if (item.FileUrl.StartsWith("data:image"))
                        {
                            var base64Data = item.FileUrl.Split(',')[1];
                            var bytes = Convert.FromBase64String(base64Data);
                            var ext = item.MimeType.Split('/')[1].Replace("jpeg", "jpg");
                            var newName = $"Staff_{DateTime.Now:yyyyMMdd_HHmmss_fff}.{ext}";
                            var filePath = Path.Combine(folderPath, newName);
                            File.WriteAllBytes(filePath, bytes);
                            
                            item.FileName = newName;
                            item.FileUrl = newName;
                            request.Staff.ProfileImage = newName;
                        }
                    }
                }

                var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = null };
                var headerJson = JsonSerializer.Serialize(request.Staff, jsonOptions);

                var parameters = new Dictionary<string, string>
                {
                    { "PublicId", request.PublicId.ToString() },
                    { "HeaderJson", headerJson },
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateStaff", parameters);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                    return new ApiResponse<StaffResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                if (ds.Tables[0].Columns.Contains("StatusCode") && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    StaffResponse data = null;
                    if (statusCode >= 200 && statusCode < 300 && ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                        data = DataRowToObject.CreateItemFromRow<StaffResponse>(ds.Tables[1].Rows[0]);

                    return ApiResponse<StaffResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<StaffResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<StaffResponse>
                {
                    Success = false,
                    Message = "Error saving Staff",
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_DeleteStaff", parameters);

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
                    Message = "Error deleting Staff",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

        public async Task<ApiResponse<StaffResponse>> VerifyPinAsync(string pin)
        {
            try
            {
                if (string.IsNullOrEmpty(pin))
                    return new ApiResponse<StaffResponse> { Success = false, Message = "PIN is required", StatusCode = 400 };

                var parameters = new Dictionary<string, string>
                {
                    { "PIN", pin }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_VerifyStaffPin", parameters);

                if (ds == null || ds.Tables.Count == 0)
                    return new ApiResponse<StaffResponse> { Success = false, Message = "No response from database", StatusCode = 500 };

                // Status table is the last table
                var statusTable = ds.Tables[ds.Tables.Count - 1];
                if (statusTable.Columns.Contains("StatusCode") && statusTable.Rows.Count > 0)
                {
                    var row = statusTable.Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    StaffResponse data = null;
                    if (statusCode == 200 && ds.Tables.Count > 1 && ds.Tables[0].Rows.Count > 0)
                    {
                        data = DataRowToObject.CreateItemFromRow<StaffResponse>(ds.Tables[0].Rows[0]);
                    }

                    return ApiResponse<StaffResponse>.FromSP(data, statusCode, message);
                }
                else
                {
                    return new ApiResponse<StaffResponse> { Success = false, Message = "Invalid SP response", StatusCode = 500 };
                }
            }
            catch (Exception ex)
            {
                return new ApiResponse<StaffResponse>
                {
                    Success = false,
                    Message = "Error verifying PIN",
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

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Staff_BulkDelete", parameters);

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
                    Message = "Error bulk deleting Staff",
                    Errors = new List<string> { ex.Message },
                    StatusCode = 500
                };
            }
        }

    }

}