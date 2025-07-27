using App.Core.Interfaces;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OrderItemEntity = App.Core.Entities.OrderManagment.OrderItem;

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
            var query = await _orderItemRepository.GetQueryable();

            var result = await query
                .Include(x => x.Product)
                .ToListAsync();

            return result;
        }


        public async Task<OrderItemEntity?> GetOrderItemByIdAsync(int id)
        {
            return await _orderItemRepository.GetByIdAsync(id);
        }

        public async Task AddOrderItemAsync(OrderItemEntity orderItem)
        {
            _orderItemRepository.Add(orderItem);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateOrderItemAsync(OrderItemEntity orderItem)
        {
            _orderItemRepository.Update(orderItem);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteOrderItemAsync(int id)
        {
            _orderItemRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
