using ECommerce.Core.Entities;
using ECommerce.Core.Enums;

namespace ECommerce.Core.Repos
{
    public interface IOrderRepo
    {
        Task<Order?> GetOrderByIdAsync(int orderId);
        Task<Order?> GetOrderByNumberAsync(string orderNumber);
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
        Task<List<Order>> GetUserOrdersAsync(string userId);
        Task<List<Order>> GetAllOrdersAsync(int pageNumber = 1, int pageSize = 20);
        Task<List<Order>> GetOrdersByStatusAsync(OrderStatus status);
        Task<Order> CreateOrderAsync(Order order);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task<bool> CancelOrderAsync(int orderId, string reason);
        Task<int> GetUserOrderCountAsync(string userId);
        string GenerateOrderNumber();
    }
}