using OrderItemEntity = App.Core.Entities.OrderManagment.OrderItem;
using App.Core.Interfaces;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;
using App.Core.Interfaces.Services.OrderManagement;

namespace App.Services.Services.Order
{
    public class OrderItemService : IOrderItemService
    {
        private readonly ILogger<OrderItemService> _logger;
        private readonly IGenericRepository<OrderItemEntity> _orderItemRepository;
        private readonly IUnitOfWork _unitOfWork;

        public OrderItemService(
            IGenericRepository<OrderItemEntity> orderItemRepository,
            ILogger<OrderItemService> logger,
            IUnitOfWork unitOfWork)
        {
            _orderItemRepository = orderItemRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<OrderItemEntity>> GetAllOrderItemsAsync()
        {
            return await _orderItemRepository.GetAllAsync();
        }

        public async Task<OrderItemEntity?> GetOrderItemByIdAsync(int id)
        {
            return await _orderItemRepository.GetByIdAsync(id);
        }

        public async Task AddOrderItemAsync(OrderItemEntity orderItem)
        {
            _orderItemRepository.Add(orderItem);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateOrderItemAsync(OrderItemEntity orderItem)
        {
            _orderItemRepository.Update(orderItem);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteOrderItemAsync(int id)
        {
            _orderItemRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
