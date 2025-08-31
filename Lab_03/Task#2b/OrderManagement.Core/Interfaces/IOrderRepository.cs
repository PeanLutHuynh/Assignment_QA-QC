using OrderManagement.Core.Models;

namespace OrderManagement.Core.Interfaces
{
    /// <summary>
    /// Interface cho Order Repository để dễ dàng Mock trong Unit Test
    /// </summary>
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<List<Order>> GetAllOrdersAsync();
        Task<Order> UpdateOrderAsync(Order order);
        Task<bool> DeleteOrderAsync(int id);
        Task<bool> OrderExistsAsync(int id);
    }
}
