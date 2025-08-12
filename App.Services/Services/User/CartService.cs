using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Infrastructure.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Services.Services.User
{
    public class CartService : ICartService
    {
        private readonly ILogger<CartService> _logger;
        private readonly IGenericRepository<Cart> _cartRepository;
        private readonly IGenericRepository<App.Core.Entities.ProductManagment.Product> _productRepository; // Ürünleri almak için repository
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserService userService;

        public CartService(
            IGenericRepository<Cart> cartRepository,
            ILogger<CartService> logger,
            IUnitOfWork unitOfWork,
            UserService userService,
            IGenericRepository<Core.Entities.ProductManagment.Product> productRepository)
        {
            _cartRepository = cartRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            this.userService = userService;
            _productRepository = productRepository;
        }

        //Kullanýcýnýn kartýný getirir.
        public async Task<IEnumerable<Cart>> GetAllCartsAsync()
        {
            var query = await _cartRepository.GetQueryable();

            var carts = query.Include(x => x.CartItems).ToList();

            return carts;
        }

        public async Task<Cart?> GetCartByIdAsync(int id)
        {
            /*
            var user = await userService.GetCurrentUserAsync();

            if (user == null)
            {
                throw new UnauthorizedAccessException("Kullanýcý bulunamadý.");
            }

            var cartQuery = await _cartRepository.GetQueryable();

            var cart = await cartQuery
                .Include(c => c.AppUser)
                .Include(c => c.CartItems)!
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.AppUser!.Id == user.Id);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem>()
                };

                _cartRepository.Add(cart);
            }

            var existingItem = cart.CartItems!
                .FirstOrDefault(ci => ci.ProductId == productId);

            if (existingItem == null)
            {
                throw new UnauthorizedAccessException("Kullanýcý bulunamadý.");
            }



            */

            return await _cartRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Sepete ürün ekler. Eðer kullanýcý giriþ yapmamýþsa UnauthorizedAccessException fýrlatýr. ProductId ile belirtilen ürün sepete eklenir. Eðer sepet yoksa yeni bir sepet oluþturulur.
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        /// <exception cref="Exception"></exception>
        public async Task AddCartAsync(int productId)
        {
            var user = await userService.GetCurrentUserAsync();

            if (user == null)
            {
                _logger.LogError("Kullanýcý bulunamadý.");
                throw new UnauthorizedAccessException("Kullanýcý giriþ yapmamýþ.");
            }

            var cartQuery = await _cartRepository.GetQueryable();

            var cart = await cartQuery
                .Include(c => c.AppUser)
                .Include(c => c.CartItems)!
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.AppUser!.Id == user.Id);

            var isNewCart = false;

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    CartItems = new List<CartItem>()
                };

                _cartRepository.Add(cart); // Yeni cart'ý ekledik
                isNewCart = true;
            }

            var existingItem = cart.CartItems!
                .FirstOrDefault(ci => ci.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += 1;
                existingItem.TotalPrice = existingItem.Quantity * existingItem.Product!.RegularPrice;
            }
            else
            {
                var product = await _productRepository.GetByIdAsync(productId);

                if (product == null)
                    throw new Exception("Ürün bulunamadý.");

                cart.CartItems!.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = 1,
                    TotalPrice = product.RegularPrice,
                });
            }

            // Sadece var olan cart'larda update yapýlmalý
            if (!isNewCart)
            {
                _cartRepository.Update(cart);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateCartAsync(Cart cart)
        {
            _cartRepository.Update(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        //Müþterinin sepetini/cart'ýný komple siler. CartItemler de direkt silinir!
        public async Task DeleteCartAsync(string userId)
        {
            var user = await userService.GetCurrentUserAsync();

            if (user != null)
            {
                var cartQuery = await GetQueryableCartsAsync();

                var cart = await cartQuery.Where(x => x.UserId == user.Id).FirstOrDefaultAsync();

                if(cart != null)
                {
                    _cartRepository.Delete(cart.Id);
                }
            }
        }

        public Task<IQueryable<Cart>> GetQueryableCartsAsync()
        {
            return _cartRepository.GetQueryable();
        }

        //Ýlgili kullanýcýnýn ýd'sine göre cartýný getirir!
        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            var query = await GetQueryableCartsAsync();

            var usersCart = await query.Where(x => x.UserId == userId).FirstOrDefaultAsync();

            return usersCart;
        }
    }
}
