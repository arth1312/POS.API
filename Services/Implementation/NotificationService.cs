using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using POS.Models;
using POS.ViewModel;
using POS.Services.Interfaces;
using POS.Helpers;

namespace POS.Services.Implementation
{
    public class NotificationService : INotificationService
    {
        private readonly GeneralFunctions _gf;

        public NotificationService(GeneralFunctions gf)
        {
            _gf = gf;
        }

        public async Task<ApiResponse<string>> InsertNotificationAsync(NotificationInsertRequest model)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "UserId", model.UserId.ToString() },
                    { "Title", model.Title },
                    { "Message", model.Message },
                    { "NotificationType", model.NotificationType },
                    { "ReferenceId", model.ReferenceId?.ToString() ?? "" },
                    { "ReferenceTable", model.ReferenceTable ?? "" },
                    { "CreatedBy", model.CreatedBy ?? "" }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Insert_Notification", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string message = row["StatusMessage"]?.ToString() ?? "";

                    if (statusCode == 1 || statusCode == 200)
                    {
                        return new ApiResponse<string> { Success = true, Message = message };
                    }
                    else
                    {
                        return new ApiResponse<string> { Success = false, Message = message };
                    }
                }
                return new ApiResponse<string> { Success = false, Message = "No response from database." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<List<NotificationDto>>> GetNotificationsAsync(long userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "UserId", userId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Get_Notifications", parameters);

                if (ds != null && ds.Tables.Count > 0)
                {
                    var list = DataRowToObject.CreateListFromTable<NotificationDto>(ds.Tables[0]);
                    return new ApiResponse<List<NotificationDto>>
                    {
                        Success = true,
                        Data = list
                    };
                }
                return new ApiResponse<List<NotificationDto>> { Success = true, Data = new List<NotificationDto>() };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<NotificationDto>> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<string>> MarkAllAsReadAsync(long userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "UserId", userId.ToString() }
                };

                await _gf.GetDataSetFromParamsAsync("USP_Mark_All_Notifications_Read", parameters);

                return new ApiResponse<string> { Success = true, Message = "Marked all as read." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<string>> DeleteNotificationAsync(long notificationId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "NotificationId", notificationId.ToString() }
                };

                await _gf.GetDataSetFromParamsAsync("USP_Delete_Notification", parameters);

                return new ApiResponse<string> { Success = true, Message = "Notification deleted." };
            }
            catch (Exception ex)
            {
                return new ApiResponse<string> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<UnreadNotificationCountDto>> GetUnreadCountAsync(long userId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "UserId", userId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_Get_Unread_Notification_Count", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var count = Convert.ToInt32(ds.Tables[0].Rows[0]["UnreadCount"]);
                    return new ApiResponse<UnreadNotificationCountDto>
                    {
                        Success = true,
                        Data = new UnreadNotificationCountDto { UnreadCount = count }
                    };
                }
                return new ApiResponse<UnreadNotificationCountDto>
                {
                    Success = true,
                    Data = new UnreadNotificationCountDto { UnreadCount = 0 }
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<UnreadNotificationCountDto> { Success = false, Message = ex.Message };
            }
        }

        public async Task<ApiResponse<string>> SoftDeleteOldNotificationsAsync(SoftDeleteOldNotificationsRequest model)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "DaysOld", model.DaysOld.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_SoftDeleteOldNotifications", parameters);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var row = ds.Tables[0].Rows[0];
                    int statusCode = Convert.ToInt32(row["StatusCode"]);
                    string statusMessage = row["StatusMessage"].ToString() ?? "";

                    return new ApiResponse<string>
                    {
                        Success = statusCode >= 200 && statusCode < 300,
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
    }
}
