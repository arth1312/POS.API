using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using POS.Models;
using POS.Services.Interfaces;
using POS.Helpers; // Assuming GeneralFunctions and DataRowToObject are here based on other services

namespace POS.Services.Implementation
{
    public class ReceiptService : IReceiptService
    {
        private readonly GeneralFunctions _gf;

        public ReceiptService(GeneralFunctions generalFunctions)
        {
            _gf = generalFunctions;
        }

        public async Task<ApiResponse<ReceiptResponse>> GetReceiptAsync(int orderId)
        {
            try
            {
                var parameters = new Dictionary<string, string>
                {
                    { "OrderId", orderId.ToString() }
                };

                var ds = await _gf.GetDataSetFromParamsAsync("USP_GetReceipt", parameters);

                if (ds == null || ds.Tables.Count == 0)
                {
                    return new ApiResponse<ReceiptResponse> { Success = false, Message = "No response from database", StatusCode = 500 };
                }

                var response = new ReceiptResponse();

                // Table 0: Header
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    response.Header = DataRowToObject.CreateItemFromRow<ReceiptHeader>(ds.Tables[0].Rows[0]);
                }
                else
                {
                    return new ApiResponse<ReceiptResponse> { Success = false, Message = "Order not found", StatusCode = 404 };
                }

                // Table 1: Items
                if (ds.Tables.Count > 1)
                {
                    response.Items = DataRowToObject.CreateListFromTable<ReceiptItem>(ds.Tables[1]);
                }
                else
                {
                    response.Items = new List<ReceiptItem>();
                }

                // Table 2: Payment
                if (ds.Tables.Count > 2 && ds.Tables[2].Rows.Count > 0)
                {
                    response.Payment = DataRowToObject.CreateItemFromRow<ReceiptPayment>(ds.Tables[2].Rows[0]);
                }

                return new ApiResponse<ReceiptResponse>
                {
                    Success = true,
                    Message = "Receipt retrieved successfully",
                    StatusCode = 200,
                    Data = response
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<ReceiptResponse>
                {
                    Success = false,
                    Message = "Error retrieving receipt: " + ex.Message,
                    StatusCode = 500
                };
            }
        }
    }
}
