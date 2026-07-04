using System.Data;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: IStaffService
    // ==========================================
    public interface IStaffService
    {
        Task<ApiResponse<StaffResponse>> GetByIdAsync(Guid publicId, bool includeDropdowns = false);
        Task<ApiResponse<List<StaffResponse>>> GetAllAsync(string? searchText = null, string? sortBy = "FullName", string? sortOrder = "ASC", int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<StaffResponse>> InsertAsync(StaffInsertRequest request, List<IFormFile>? files = null);
        Task<ApiResponse<StaffResponse>> UpdateAsync(StaffUpdateRequest request, List<IFormFile>? files = null);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
        Task<ApiResponse<object>> BulkDeleteAsync(BulkDeleteRequest request);
        Task<ApiResponse<StaffResponse>> VerifyPinAsync(string pin);
    }

}