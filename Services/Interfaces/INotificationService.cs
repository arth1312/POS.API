using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;
using POS.ViewModel;

namespace POS.Services.Interfaces
{
    public interface INotificationService
    {
        Task<ApiResponse<string>> InsertNotificationAsync(NotificationInsertRequest model);
        Task<ApiResponse<List<NotificationDto>>> GetNotificationsAsync(long userId);
        Task<ApiResponse<string>> MarkAllAsReadAsync(long userId);
        Task<ApiResponse<string>> DeleteNotificationAsync(long notificationId);
        Task<ApiResponse<UnreadNotificationCountDto>> GetUnreadCountAsync(long userId);
        Task<ApiResponse<string>> SoftDeleteOldNotificationsAsync(SoftDeleteOldNotificationsRequest model);
    }
}
