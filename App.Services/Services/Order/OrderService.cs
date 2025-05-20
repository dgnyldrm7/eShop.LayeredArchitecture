using App.Core.Entities.OrderManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.UnitOfWork;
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
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateOrderAsync(OrderEntity order)
        {
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteOrderAsync(int id)
        {
            _orderRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
