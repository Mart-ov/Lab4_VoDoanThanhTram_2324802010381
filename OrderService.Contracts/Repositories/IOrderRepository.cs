using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderService.Contracts.Enums;
using OrderService.Contracts.Models;

namespace OrderService.Contracts.Repositories
{
    public interface IOrderRepository
    {
        Task<Order> AddAsync(Order order);

        // Lấy đơn hàng theo Id
        Task<Order?> GetByIdAsync(Guid orderId);

        // Lấy tất cả đơn hàng của một user
        Task<List<Order>> GetByUserIdAsync(string userId);

        // Cập nhật đơn hàng
        Task<Order?> UpdateAsync(Order order);

        // Xóa đơn hàng
        Task<bool> DeleteAsync(Guid orderId);
        Task<bool> ChangeOrderStatusAsync(Guid orderId, OrderStatusEnum status, string updatedBy, string note); // Đổi trạng thái
    }
}
