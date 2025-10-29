using App.Core.Entities.OrderManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderEntity = App.Core.Entities.OrderManagment.Order;

namespace App.Services.Services.Order
{
    public class OrderService : IOrderService
    {
        private readonly ILogger<OrderService> _logger;
        private readonly IGenericRepository<OrderEntity> _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(
            IGenericRepository<OrderEntity> orderRepository,
            ILogger<OrderService> logger,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<OrderEntity>> GetAllOrdersAsync()
        {
            return await _orderRepository.GetAllAsync();
        }

        public async Task<OrderEntity?> GetOrderByIdAsync(int id)
        {
            return await _orderRepository.GetByIdAsync(id);
        }

        public async Task AddOrderAsync(OrderEntity order)
        {
            _orderRepository.Add(order);
        }

        public async Task UpdateOrderAsync(OrderEntity order)
        {
            _orderRepository.Update(order);
        }

        public async Task DeleteOrderAsync(int id)
        {
            _orderRepository.Delete(id);
        }

        public async Task<List<OrderEntity>> GetOrdersByUserIdAsync(string userId)
        {
            var queryable = await _orderRepository.GetQueryable();

            return queryable
                .Where(o => o.UserId == userId)
                .Include(o => o.Shipping)
                .Include(o => o.Payment)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(x => x.OrderItems)
                    .ThenInclude(xi => xi.ReturnRequest)
                .OrderByDescending(x => x.Id)
                .ToList();
        }

        public async Task<IQueryable<OrderEntity>> GetOrderQueryAsync()
        {
            return await _orderRepository.GetQueryable();
        }
    }
}
