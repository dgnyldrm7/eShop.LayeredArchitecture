using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Infrastructure.User;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace App.Services.Services.User
{
    public class CartItemService : ICartItemService
    {
        private readonly ILogger<CartItemService> _logger;
        private readonly IGenericRepository<CartItem> _cartItemRepository;
        private readonly IGenericRepository<App.Core.Entities.ProductManagment.Product> _productRepository; // Product repository to fetch product details
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ICartService _cartService;
        private readonly UserService _userService;

        public CartItemService(
            IGenericRepository<CartItem> cartItemRepository,
            ILogger<CartItemService> logger,
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            ICartService cartService,
            IGenericRepository<Core.Entities.ProductManagment.Product> productRepository,
            UserService userService)
        {
            _cartItemRepository = cartItemRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _cartService = cartService;
            _productRepository = productRepository;
            _userService = userService;
        }

        public async Task<IEnumerable<CartItem>> GetAllCartItemsAsync()
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                _logger.LogWarning("User ID is null or empty. Cannot retrieve cart items.");
                return Enumerable.Empty<CartItem>();
            }

            // Sepet öðelerini alýrken, kullanýcýnýn sepetini filtrele
            var cartQuery = await _cartService.GetQueryableCartsAsync();

            var cart = await cartQuery
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                _logger.LogWarning("Cart for user ID {UserId} not found.", userId);
                return Enumerable.Empty<CartItem>();
            }

            // Sepet öðelerini kullanýcýnýn sepetine göre filtrele
            var cartItemsQuery = await _cartItemRepository.GetQueryable();

            var cartItems = await cartItemsQuery
                .Where(ci => ci.CartId == cart.Id)
                .Include(ci => ci.Product)
                .ToListAsync();

            return cartItems;
        }

        public async Task<CartItem?> GetCartItemByIdAsync(int id)
        {
            var query = await _cartItemRepository.GetQueryable();
            
            return await query
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id);
        }


        //Sepete (CartItem) ürün ekleme iþlemi
        public async Task AddCartItemAsync(CartItem cartItem)
        {
            //Sonradan doldurulacak!
        }




        public async Task UpdateCartItemAsync(CartItem cartItem)
        {
            _cartItemRepository.Update(cartItem);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        //Sepetten ürün silme iþlemi
        public async Task DeleteCartItemAsync(int id)
        {
            var query = await _cartItemRepository.GetQueryable();
            var cartItem = await query
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cartItem != null)
            {
                _cartItemRepository.Delete(id);
                await _unitOfWork.SaveChangesAsync(CancellationToken.None);
            }
            else
            {
                _logger.LogWarning("Cart item with ID {Id} not found.", id);
            }
        }

        public Task<IQueryable<CartItem>> GetQueryableCartItemsAsync()
        {
            return _cartItemRepository.GetQueryable();
        }




        //Sepetinde kaç tane ürün var bunu hesaplar!
        public async Task<int> GetCartItemCountAsync()
        {
            var user = await _userService.GetCurrentUserAsync();

            if(user == null)
            {
                throw new ArgumentNullException(nameof(user));
            }

            var cartQueryable = await _cartService.GetQueryableCartsAsync();

            var cartItemCount = await cartQueryable
                .Where(x => x.AppUser!.Id == user.Id)
                .SelectMany(x => x.CartItems!)
                .SumAsync(ci => ci.Quantity);

            return cartItemCount;
        }
    }
}
