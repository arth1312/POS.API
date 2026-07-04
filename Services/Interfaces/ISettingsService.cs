using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface ISettingsService
    {
        Task<ApiResponse<List<SettingsMaster>>> GetSettingsAsync(string? settingKey = null);
        Task<ApiResponse<object>> UpdateSettingAsync(UpdateSettingRequest request);
    }
}
