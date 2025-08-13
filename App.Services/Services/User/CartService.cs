using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.Attributes;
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
        private readonly IProductPriceService productPriceService;

        public CartService(
            IGenericRepository<Cart> cartRepository,
            ILogger<CartService> logger,
            IUnitOfWork unitOfWork,
            UserService userService,
            IGenericRepository<Core.Entities.ProductManagment.Product> productRepository,
            IProductPriceService productPriceService)
        {
            _cartRepository = cartRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
            this.userService = userService;
            _productRepository = productRepository;
            this.productPriceService = productPriceService;
        }

        //Kullanıcının kartını getirir.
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
                throw new UnauthorizedAccessException("Kullanıcı bulunamadı.");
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
                throw new UnauthorizedAccessException("Kullanıcı bulunamadı.");
            }



            */

            return await _cartRepository.GetByIdAsync(id);
        }

        /// <summary>
        /// Sepete ürün ekler. Eğer kullanıcı giriş yapmamışsa UnauthorizedAccessException fırlatır. ProductId ile belirtilen ürün sepete eklenir. Eğer sepet yoksa yeni bir sepet oluşturulur.
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        /// <exception cref="UnauthorizedAccessException"></exception>
        /// <exception cref="Exception"></exception>
        public async Task AddCartAsync(int productId, int? optionId = null, decimal? price = null, int quantity = 1)
        {
            var user = await userService.GetCurrentUserAsync();
            if (user == null)
                throw new UnauthorizedAccessException("Kullanıcı giriş yapmamış.");

            var cartQuery = await _cartRepository.GetQueryable();
            var cart = await cartQuery
                .Include(c => c.AppUser)
                .Include(c => c.CartItems)!
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.Category)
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
                _cartRepository.Add(cart);
                isNewCart = true;
            }

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                throw new Exception("Ürün bulunamadı.");

            var existingItem = cart.CartItems!
                .FirstOrDefault(ci => ci.ProductId == productId && ci.ProductAttributeOptionId == optionId);

            decimal unitPrice;

            // 1️- Eğer optionId varsa her zaman productPriceService kullan
            if (optionId.HasValue)
            {
                var productAttributePrice = await productPriceService.GetPriceAsync(productId, optionId.Value);
                unitPrice = productAttributePrice ?? product.RegularPrice;
            }
            else
            {
                // 2️- OptionId yoksa RegularPrice kullan
                unitPrice = product.RegularPrice;
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
                existingItem.UnitPrice = unitPrice;
                existingItem.TotalPrice = existingItem.Quantity * unitPrice;
            }
            else
            {
                cart.CartItems!.Add(new CartItem
                {
                    ProductId = productId,
                    ProductAttributeOptionId = optionId,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    TotalPrice = unitPrice * quantity
                });
            }

            if (!isNewCart)
                _cartRepository.Update(cart);

            await _unitOfWork.SaveChangesAsync();
        }



        public async Task UpdateCartAsync(Cart cart)
        {
            _cartRepository.Update(cart);
            await _unitOfWork.SaveChangesAsync();
        }

        //Müşterinin sepetini/cart'ını komple siler. CartItemler de direkt silinir!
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

        //İlgili kullanıcının ıd'sine göre cartını getirir!
        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            var query = await GetQueryableCartsAsync();

            var usersCart = await query.Where(x => x.UserId == userId).FirstOrDefaultAsync();

            return usersCart;
        }
    }
}
