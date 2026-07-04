using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IReservationMasterService
    // ==========================================
    public interface IReservationMasterService
    {
        Task<ApiResponse<ReservationMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<ReservationMasterResponse>>> GetAllAsync(string? searchText = null, string? reservationDate = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<ReservationMasterResponse>> InsertAsync(ReservationMasterInsertRequest request);
        Task<ApiResponse<ReservationMasterResponse>> UpdateAsync(ReservationMasterUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
        Task<ApiResponse<string>> SendReservationRemindersAsync();
    }

}