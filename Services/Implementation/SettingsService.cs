using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;
using POS.Helpers;

namespace POS.Services.Implementation
{
    public class SettingsService : ISettingsService
    {
        private readonly GeneralFunctions _gf;

        public SettingsService(GeneralFunctions gf)
        {
            _gf = gf;
        }

        public async Task<ApiResponse<List<SettingsMaster>>> GetSettingsAsync(string? settingKey = null)
        {
            try
            {
                var parameters = new Dictionary<string, string>();
                if (!string.IsNullOrEmpty(settingKey))
                {
                    parameters.Add("SettingKey", settingKey);
                }

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetSettings", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var settings = DataRowToObject.CreateListFromTable<SettingsMaster>(ds.Tables[0]);
                    return ApiResponse<List<SettingsMaster>>.Ok(settings, "Settings retrieved successfully");
                }

                return ApiResponse<List<SettingsMaster>>.Ok(new List<SettingsMaster>(), "No settings found");
            }
            catch (Exception ex)
            {
                return ApiResponse<List<SettingsMaster>>.ServerError(ex.Message);
            }
        }

        public async Task<ApiResponse<object>> UpdateSettingAsync(UpdateSettingRequest request)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "SettingKey", request.SettingKey },
                    { "SettingValue", request.SettingValue },
                    { "UpdatedBy", request.UpdatedBy }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_UpdateSetting", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    return ApiResponse<object>.FromSP(null, statusCode, message);
                }
                
                return ApiResponse<object>.ServerError("Failed to update setting");
            }
            catch (Exception ex)
            {
                return ApiResponse<object>.ServerError(ex.Message);
            }
        }
    }
}
