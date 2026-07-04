using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IAttendanceService
    // ==========================================
    public interface IAttendanceService
    {
        Task<ApiResponse<AttendanceResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<AttendanceResponse>>> GetAllAsync(POS.ViewModels.AttendancePaginationViewModel request);
        Task<ApiResponse<AttendanceResponse>> InsertAsync(AttendanceInsertRequest request);
        Task<ApiResponse<AttendanceResponse>> UpdateAsync(AttendanceUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}