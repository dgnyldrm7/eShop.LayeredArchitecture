using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class CartService : ICartService
    {
        private readonly ILogger<CartService> _logger;
        private readonly IGenericRepository<Cart> _cartRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CartService(
            IGenericRepository<Cart> cartRepository,
            ILogger<CartService> logger,
            IUnitOfWork unitOfWork)
        {
            _cartRepository = cartRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Cart>> GetAllCartsAsync()
        {
            return await _cartRepository.GetAllAsync();
        }

        public async Task<Cart?> GetCartByIdAsync(int id)
        {
            return await _cartRepository.GetByIdAsync(id);
        }

        public async Task AddCartAsync(Cart cart)
        {
            _cartRepository.Add(cart);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task UpdateCartAsync(Cart cart)
        {
            _cartRepository.Update(cart);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteCartAsync(int id)
        {
            _cartRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
