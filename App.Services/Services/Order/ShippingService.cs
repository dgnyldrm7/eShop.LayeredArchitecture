using ShippingEntity = App.Core.Entities.OrderManagment.Shipping;
using OrderEntity = App.Core.Entities.OrderManagment.Order;
using App.Core.Interfaces;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;
using App.Core.Interfaces.Services.OrderManagement;
using Microsoft.EntityFrameworkCore;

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


        public async Task<ShippingEntity?> GetShippingByTrackingNumberAsync(string trackingNumber, string email)
        {
            if(string.IsNullOrEmpty(trackingNumber))
            {
                return null;
            }

            var shippingQuery = await _shippingRepository.GetQueryable();

            var shipping = await shippingQuery
                .Include(s => s.Order)
                .ThenInclude(o => o!.AppUser)
                .ThenInclude(u => u!.Orders)
                .FirstOrDefaultAsync(s => s.TrackingNumber == trackingNumber);

            if (shipping == null)
            {
                return null;
            }

            if(!(shipping.Order!.AppUser!.Email == email))
            {
                return null;
            }

            return shipping;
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
