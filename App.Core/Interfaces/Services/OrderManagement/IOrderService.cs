using App.Core.Entities.OrderManagment;

namespace App.Core.Interfaces.Services.OrderManagement
{
    public interface IOrderService
    {
        Task<IQueryable<Order>> GetOrderQueryAsync();
        Task<IEnumerable<Order>> GetAllOrdersAsync();
        Task<List<Order>> GetOrdersByUserIdAsync(string userId);
        Task<Order?> GetOrderByIdAsync(int id);
        Task AddOrderAsync(Order order);
        Task UpdateOrderAsync(Order order);
        Task DeleteOrderAsync(int id);
    }
}
