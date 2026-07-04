using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using POS.Helpers;
using POS.Models;
using POS.Services.Interfaces;
using POS.ViewModel;

namespace POS.Services
{
    public class AppUserService : IAppUserService
    {
        private readonly GeneralFunctions _gf;

        public AppUserService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<string>> InsertUserAsync(UserInsertRequest model)
        {
            try
            {
                var userJson = JsonSerializer.Serialize(model);
                var parameters = new Dictionary<string, string>
                {
                    { "UserJson", userJson }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Insert_User", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string statusMessage = row["StatusMessage"].ToString() ?? "";

                    return new ApiResponse<string>
                    {
                        Success = statusCode == 200,
                        Message = statusMessage
                    };
                }
                return new ApiResponse<string> { Success = false, Message = "No response from database." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<AppUser>> GetUserProfileAsync(long id)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "Id", id.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Get_User_Profile", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var dataRow = ds.Tables[0].Rows[0];
                    if (ds.Tables[0].Columns.Contains("StatusCode"))
                    {
                        return new ApiResponse<AppUser>
                        {
                            Success = Convert.ToInt32(dataRow["StatusCode"]) == 200,
                            Message = dataRow["StatusMessage"].ToString() ?? ""
                        };
                    }
                    
                    var user = DataRowToObject.CreateItemFromRow<AppUser>(dataRow);
                    return new ApiResponse<AppUser>
                    {
                        Success = true,
                        Data = user
                    };
                }
                return new ApiResponse<AppUser> { Success = false, Message = "Not found." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<AppUser> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<string>> UpdateUserProfileAsync(UserUpdateRequest model)
        {
            try
            {
                var userJson = JsonSerializer.Serialize(model);
                var parameters = new Dictionary<string, string>
                {
                    { "UserJson", userJson }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Update_User_Profile", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string statusMessage = row["StatusMessage"].ToString() ?? "";

                    return new ApiResponse<string>
                    {
                        Success = statusCode == 200,
                        Message = statusMessage
                    };
                }
                return new ApiResponse<string> { Success = false, Message = "No response from database." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<List<AppUser>>> GetAllUsersAsync()
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                var ds = await _gf.GetDataSetFromParamsAsync("USP_Get_All_Users", parameters);

                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Columns.Contains("StatusCode"))
                    {
                        var row = ds.Tables[0].Rows[0];
                        return new ApiResponse<List<AppUser>>
                        {
                            Success = Convert.ToInt32(row["StatusCode"]) == 200,
                            Message = row["StatusMessage"].ToString() ?? ""
                        };
                    }

                    var list = DataRowToObject.CreateListFromTable<AppUser>(ds.Tables[0]);
                    return new ApiResponse<List<AppUser>>
                    {
                        Success = true,
                        Data = list
                    };
                }
                return new ApiResponse<List<AppUser>> { Success = true, Data = new List<AppUser>() };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<AppUser>> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<string>> DeleteUserAsync(long id)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "Id", id.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Delete_User", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string statusMessage = row["StatusMessage"].ToString() ?? "";

                    return new ApiResponse<string>
                    {
                        Success = statusCode == 200,
                        Message = statusMessage
                    };
                }
                return new ApiResponse<string> { Success = false, Message = "No response from database." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<List<UserAccess>>> GetUserAccessAsync(long userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "UserId", userId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Get_User_Access", parameters);

                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Columns.Contains("StatusCode"))
                    {
                        var row = ds.Tables[0].Rows[0];
                        return new ApiResponse<List<UserAccess>>
                        {
                            Success = Convert.ToInt32(row["StatusCode"]) == 200,
                            Message = row["StatusMessage"].ToString() ?? ""
                        };
                    }

                    var list = DataRowToObject.CreateListFromTable<UserAccess>(ds.Tables[0]);
                    return new ApiResponse<List<UserAccess>>
                    {
                        Success = true,
                        Data = list
                    };
                }
                return new ApiResponse<List<UserAccess>> { Success = true, Data = new List<UserAccess>() };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<UserAccess>> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<string>> UpdateUserAccessAsync(UserAccessUpdateRequest model)
        {
            try
            {
                var accessJson = JsonSerializer.Serialize(model);
                var parameters = new Dictionary<string, string>
                {
                    { "AccessJson", accessJson }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Update_User_Access", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string statusMessage = row["StatusMessage"].ToString() ?? "";

                    return new ApiResponse<string>
                    {
                        Success = statusCode == 200,
                        Message = statusMessage
                    };
                }
                return new ApiResponse<string> { Success = false, Message = "No response from database." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<List<UserAccess>>> GetAllUserAccessAsync()
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                var ds = await _gf.GetDataSetFromParamsAsync("USP_Get_All_User_Access", parameters);

                if (ds != null && ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Columns.Contains("StatusCode"))
                    {
                        var row = ds.Tables[0].Rows[0];
                        return new ApiResponse<List<UserAccess>>
                        {
                            Success = Convert.ToInt32(row["StatusCode"]) == 200,
                            Message = row["StatusMessage"].ToString() ?? ""
                        };
                    }

                    var list = DataRowToObject.CreateListFromTable<UserAccess>(ds.Tables[0]);
                    return new ApiResponse<List<UserAccess>>
                    {
                        Success = true,
                        Data = list
                    };
                }
                return new ApiResponse<List<UserAccess>> { Success = true, Data = new List<UserAccess>() };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<UserAccess>> { Success = false, Message = ex.Message };
            }
        }
    }
}
