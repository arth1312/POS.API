using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;
using POS.ViewModel;

namespace POS.Services.Interfaces
{
    public interface IAppUserService
    {
        Task<ApiResponse<string>> InsertUserAsync(UserInsertRequest model);
        Task<ApiResponse<AppUser>> GetUserProfileAsync(long id);
        Task<ApiResponse<string>> UpdateUserProfileAsync(UserUpdateRequest model);
        Task<ApiResponse<List<AppUser>>> GetAllUsersAsync();
        Task<ApiResponse<string>> DeleteUserAsync(long id);

        Task<ApiResponse<List<UserAccess>>> GetUserAccessAsync(long userId);
        Task<ApiResponse<string>> UpdateUserAccessAsync(UserAccessUpdateRequest model);
        Task<ApiResponse<List<UserAccess>>> GetAllUserAccessAsync();
    }
}
