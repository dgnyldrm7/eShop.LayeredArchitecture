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
            // Login user
            var user = await _userService.GetCurrentUserAsync();

            // Guest user (SessionId)
            var sessionId = _httpContextAccessor.HttpContext?.Request.Cookies["Morlido_Cart_SessionID"];

            // Query
            var cartQuery = await _cartService.GetQueryableCartsAsync();

            Cart? cart = null;

            if (user != null)
            {
                cart = await cartQuery
                    .Include(c => c.CartItems!)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p!.Category)

                    // ✔ Ürüne bağlı tüm attribute değerlerini çek
                    .Include(c => c.CartItems!)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p!.AttributeValues!)
                                .ThenInclude(av => av.ProductAttribute)

                    .Include(c => c.CartItems!)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p!.AttributeValues!)
                                .ThenInclude(av => av.ProductAttributeOption)

                    .FirstOrDefaultAsync(c => c.UserId == user.Id);
            }
            else if (!string.IsNullOrEmpty(sessionId))
            {
                cart = await cartQuery
                    .Include(c => c.CartItems!)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p!.Category)

                    // ✔ Guest için de attribute’ları çek
                    .Include(c => c.CartItems!)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p!.AttributeValues!)
                                .ThenInclude(av => av.ProductAttribute)

                    .Include(c => c.CartItems!)
                        .ThenInclude(ci => ci.Product)
                            .ThenInclude(p => p!.AttributeValues!)
                                .ThenInclude(av => av.ProductAttributeOption)

                    .FirstOrDefaultAsync(c => c.CartSessionId == sessionId);
            }

            if (cart == null || cart.CartItems == null)
                return Enumerable.Empty<CartItem>();

            return cart.CartItems;
        }


        public async Task<CartItem?> GetCartItemByIdAsync(int id)
        {
            var query = await _cartItemRepository.GetQueryable();


            return await query
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id);
        }


        //Sepete (CartItem) ürün ekleme işlemi
        public async Task AddCartItemAsync(CartItem cartItem)
        {
            //Sonradan doldurulacak!
        }




        public async Task UpdateCartItemAsync(CartItem cartItem)
        {
            _cartItemRepository.Update(cartItem);
            await _unitOfWork.SaveChangesAsync();
        }

        //Sepetten ürün silme işlemi
        public async Task DeleteCartItemAsync(int id)
        {
            var query = await _cartItemRepository.GetQueryable();
            var cartItem = await query
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cartItem != null)
            {
                _cartItemRepository.Delete(id);

                await _unitOfWork.SaveChangesAsync();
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

            if (user == null)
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


        //SessionId ile Sepetindeki ürün sayısını hesaplar!
        public async Task<int> GetCartItemCountBySessionIdAsync(string sessionId)
        {
            var cartQueryable = await _cartService.GetQueryableCartsAsync();
            var cartItemCount = await cartQueryable
                .Where(x => x.CartSessionId == sessionId)
                .SelectMany(x => x.CartItems!)
                .SumAsync(ci => ci.Quantity);
            return cartItemCount;
        }


    }
}
