using ShippingEntity = App.Core.Entities.OrderManagment.Shipping;
using App.Core.Interfaces;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;
using App.Core.Interfaces.Services.OrderManagement;

namespace App.Services.Services.Order
{
    public class ShippingService : IShippingService
    {
        private readonly ILogger<ShippingService> _logger;
        private readonly IGenericRepository<ShippingEntity> _shippingRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ShippingService(
            IGenericRepository<ShippingEntity> shippingRepository,
            ILogger<ShippingService> logger,
            IUnitOfWork unitOfWork)
        {
            _shippingRepository = shippingRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ShippingEntity>> GetAllShippingsAsync()
        {
            return await _shippingRepository.GetAllAsync();
        }

        public async Task<ShippingEntity?> GetShippingByIdAsync(int id)
        {
            return await _shippingRepository.GetByIdAsync(id);
        }

        public async Task AddShippingAsync(ShippingEntity shipping)
        {
            _shippingRepository.Add(shipping);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateShippingAsync(ShippingEntity shipping)
        {
            _shippingRepository.Update(shipping);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteShippingAsync(int id)
        {
            _shippingRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
