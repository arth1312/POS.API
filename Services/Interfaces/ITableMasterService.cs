using System.Data;
using System.Text.Json;
using POS.Helpers; // GeneralFunctions, DataRowToObject, DbConnectionFactory
using POS.Models;

namespace POS.Services.Interfaces
{
    // ==========================================
    // Interface: ITableMasterService
    // ==========================================
    public interface ITableMasterService
    {
        Task<ApiResponse<TableMasterResponse>> GetByIdAsync(Guid publicId);
        Task<ApiResponse<List<TableMasterResponse>>> GetAllAsync(string? searchText = null, int pageNumber = 1, int pageSize = 20);
        Task<ApiResponse<TableMasterResponse>> InsertAsync(TableMasterInsertRequest request);
        Task<ApiResponse<TableMasterResponse>> UpdateAsync(TableMasterUpdateRequest request);
        Task<ApiResponse<object>> DeleteAsync(Guid publicId);
    }

}