using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class CartItemService : ICartItemService
    {
        private readonly ILogger<CartItemService> _logger;
        private readonly IGenericRepository<CartItem> _cartItemRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CartItemService(
            IGenericRepository<CartItem> cartItemRepository,
            ILogger<CartItemService> logger,
            IUnitOfWork unitOfWork)
        {
            _cartItemRepository = cartItemRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CartItem>> GetAllCartItemsAsync()
        {
            var query = await _cartItemRepository.GetQueryable();

            return await query
                .Include(ci => ci.Product)
                .ToListAsync();
        }

        public async Task<CartItem?> GetCartItemByIdAsync(int id)
        {
            return await _cartItemRepository.GetByIdAsync(id);
        }

        public async Task AddCartItemAsync(CartItem cartItem)
        {
            var query = await _cartItemRepository.GetQueryable();

            var existingCartItem = await query
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.ProductId == cartItem.ProductId && c.CartId == cartItem.CartId);

            if (existingCartItem != null)
            {
                // Varsa, güncelle
                existingCartItem.Quantity += cartItem.Quantity;
                existingCartItem.TotalPrice = existingCartItem.Quantity * existingCartItem.Product!.RegularPrice;

                _cartItemRepository.Update(existingCartItem);
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);
            }
            else
            {
                var product = await _cartItemRepository.GetByIdAsync(cartItem.ProductId);

                if (product != null)
                {
                    cartItem.TotalPrice = cartItem.Quantity * product.Product!.RegularPrice;
                }

                _cartItemRepository.Add(cartItem);
            }

            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }



        public async Task UpdateCartItemAsync(CartItem cartItem)
        {
            _cartItemRepository.Update(cartItem);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public async Task DeleteCartItemAsync(int id)
        {
            _cartItemRepository.Delete(id);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }
}
