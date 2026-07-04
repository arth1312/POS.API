using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POS.Models;

namespace POS.Services.Interfaces
{
    public interface IWasteManagementService
    {
        Task<ApiResponse<object>> ManageWasteAsync(WasteManagementRequest request);
        Task<ApiResponse<List<WasteManagementResponse>>> GetWasteReportAsync(DateTime? fromDate = null, DateTime? toDate = null);
    }
}
