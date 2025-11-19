using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace App.RazorPages.Pages
{
    [Authorize]
    public class FavoritesModel : PageModel
    {
        private readonly IFavoriteService favoriteService;
        private readonly ICartItemService cartItemService;
        private readonly ICartService cartService;
        private readonly UserService userService;
        private readonly IProductService productService;

        private readonly IProductAttributeOption productAttributeOption;
        private readonly IProductPriceService productPriceService;

        public FavoritesModel(IFavoriteService favoriteService, ICartService cartService, ICartItemService cartItemService, UserService userService, IProductService productService, IProductAttributeOption productAttributeOption, IProductPriceService productPriceService)
        {
            this.favoriteService = favoriteService;
            this.cartService = cartService;
            this.cartItemService = cartItemService;
            this.userService = userService;
            this.productService = productService;
            this.productAttributeOption = productAttributeOption;
            this.productPriceService = productPriceService;
        }

        public List<ProductDto> FavoriteProducts { get; set; } = new();
        public List<ProductDto> SuggestedProducts { get; set; } = new();

        public async Task OnGet()
        {

            var allProducts = await productService.GetAllProductsAsync();

            var random = new Random();

            SuggestedProducts = allProducts.Where(x => x.IsActive).OrderBy(x => random.Next()).Take(5).Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.DiscountPrice,
                ImageUrl = p.FirstPhotoUrl,
                Slug = p.Slug
            }).ToList();

            var user = await userService.GetCurrentUserAsync();
            if (user == null)
            {
                FavoriteProducts = new List<ProductDto>();
                return;
            }

            var userCart = await cartService.GetCartByUserIdAsync(user.Id);

            var favoriteQuery = await favoriteService.GetFavoritesQueryableAsync();

            var favorites = favoriteQuery
                .Include(f => f.Product)
                .Where(x => x.UserId == user.Id)
                .ToList(); 

            var cartItemsQuery = await cartItemService.GetQueryableCartItemsAsync();

            var userCartItems = userCart != null
                ? cartItemsQuery.Where(ci => ci.CartId == userCart.Id).ToList()
                : new List<CartItem>();


            var productAttributeOptionQuery = await productAttributeOption.GetAttributeOptionQueryableAsync();

            var productAttributePriceQuery = await productPriceService.GetProductPriceQueryableAsync();

            FavoriteProducts = favorites.Select(fav =>
            {
                var matchingCartItem = userCartItems.FirstOrDefault(ci => ci.ProductId == fav.ProductId);

                if (fav.ProductAttributeOptionId.HasValue)
                {
                    var productAttributeOptionIdFromCartItem = fav.ProductAttributeOptionId;

                    var productAttributeOption = productAttributeOptionQuery.Where(x => x.Id == productAttributeOptionIdFromCartItem).FirstOrDefault();
                    
                    var productAttributePrice = productAttributePriceQuery.Where(x => x.ProductAttributeOptionId == productAttributeOptionIdFromCartItem).FirstOrDefault();

                    decimal? selectedPrice = null;

                    string? selectedVariantName = null;

                    selectedVariantName = productAttributeOption!.Value;

                    selectedPrice = productAttributePrice!.Price;

                    return new ProductDto
                    {
                        Id = fav.ProductId,
                        CartId = matchingCartItem?.CartId ?? 0,
                        Name = fav.Product!.Name,
                        Description = fav.Product!.Description,
                        Price = fav.Product!.DiscountPrice,
                        ImageUrl = fav.Product.FirstPhotoUrl,
                        SelectedVarianPrice = selectedPrice,
                        SelectedVariant = selectedVariantName,
                        SelectedVariantOptionId = fav.ProductAttributeOptionId
                    };
                }

                return new ProductDto
                {
                    Id = fav.ProductId,
                    CartId = matchingCartItem?.CartId ?? 0,
                    Name = fav.Product!.Name,
                    Description = fav.Product!.Description,
                    Price = fav.Product!.DiscountPrice,
                    ImageUrl = fav.Product.FirstPhotoUrl,
                };

            }).ToList();
        }

        public IActionResult OnPostRemove(int productId)
        {
            // Burada favorilerden silme iþlemini yaparsýn
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostAddToCart(int productId, int? optionId)
        {
            try
            {
                await cartService.AddCartAsync(productId, optionId);
                TempData["CartAdded"] = "Ürün sepete baþarýyla eklendi.";
            }
            catch (Exception ex)
            {
                TempData["CartError"] = "Sepete ürün eklenirken bir hata oluþtu.";
            }

            return RedirectToPage();
        }


        // Favorilerden ürünü silme iþlemi
        public async Task<IActionResult> OnPostRemoveFromFavorites(int productId)
        {
            await favoriteService.DeleteFavoriteAsync(productId);

            TempData["FavoriteRemoved"] = "Ürün favorilerinizden kaldýrýldý.";
            return RedirectToPage();
        }

    }

    public class ProductDto
    {
        public int Id { get; set; }
        public int CartId { get; set; } // Sepet ID'si
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string? SelectedVariant { get; set; }
        public decimal? SelectedVarianPrice { get; set; }
        public int? SelectedVariantOptionId { get; set; }
        public string Slug { get; set; } = default!;
    }
}
