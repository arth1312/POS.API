using POS.Models;
using POS.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace POS.Services.Interfaces
{
    public interface IOrderRefundService
    {
        Task<int> CreateOrderRefund(OrderRefundInsertRequest request);
        Task<List<OrderRefundResponse>> GetOrderRefunds(int orderId);
        Task<List<OrderRefundListResponse>> GetOrderRefundList(OrderRefundListRequest request);
    }
}
