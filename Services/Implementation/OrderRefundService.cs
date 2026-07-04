using Dapper;
using Microsoft.Extensions.Configuration;
using POS.Models;
using POS.Services.Interfaces;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;

namespace POS.Services.Implementation
{
    public class OrderRefundService : IOrderRefundService
    {
        private readonly string _connectionString;

        public OrderRefundService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<int> CreateOrderRefund(OrderRefundInsertRequest request)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@OrderId", request.OrderId);
                parameters.Add("@RefundAmount", request.RefundAmount);
                parameters.Add("@RefundMethodId", request.RefundMethodId);
                parameters.Add("@Reason", request.Reason);
                parameters.Add("@ApprovedBy", request.ApprovedBy);
                parameters.Add("@CreatedBy", request.CreatedBy);

                var result = await db.QueryFirstOrDefaultAsync<int>(
                    "USP_CreateOrderRefund",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result;
            }
        }

        public async Task<List<OrderRefundResponse>> GetOrderRefunds(int orderId)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@OrderId", orderId);

                var result = await db.QueryAsync<OrderRefundResponse>(
                    "USP_GetOrderRefunds",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }

        public async Task<List<OrderRefundListResponse>> GetOrderRefundList(OrderRefundListRequest request)
        {
            using (IDbConnection db = new SqlConnection(_connectionString))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SearchText", request.SearchText);
                parameters.Add("@PageNumber", request.PageNumber);
                parameters.Add("@PageSize", request.PageSize);
                parameters.Add("@StartDate", request.StartDate);
                parameters.Add("@EndDate", request.EndDate);

                var result = await db.QueryAsync<OrderRefundListResponse>(
                    "USP_GetOrderRefundList",
                    parameters,
                    commandType: CommandType.StoredProcedure);

                return result.ToList();
            }
        }
    }
}
