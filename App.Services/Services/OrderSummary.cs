using App.Core.DTOs.Order;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Infrastructure.User;
using Microsoft.EntityFrameworkCore;

namespace App.Services.Services
{
    public class OrderSummary : IOrderSummary
    {

        private readonly UserService userService; //Sistemdeki kullanıcı teşhisi için kullanıyoruz!
        private readonly ICartService cartService;
        private readonly ICartItemService cartItemService;
        private readonly IProductAttributeOption productAttributeOption;

        public OrderSummary(UserService userService, ICartService cartService, ICartItemService cartItemService, IProductAttributeOption productAttributeOption)
        {
            this.userService = userService;
            this.cartService = cartService;
            this.cartItemService = cartItemService;
            this.productAttributeOption = productAttributeOption;
        }


        public async Task<List<OrderSummaryDto>> GetOrderSummaryAsync()
        {
            var userInSystem = await userService.GetCurrentUserAsync();

            var cartQuery = await cartService.GetQueryableCartsAsync();
            var cartItemQuery = await cartItemService.GetQueryableCartItemsAsync();
            var productAttributeOptionQuery = await productAttributeOption.GetAttributeOptionQueryableAsync();

            var customersCart = await cartQuery.FirstOrDefaultAsync(c => c.UserId == userInSystem!.Id);
            if (customersCart == null) return new List<OrderSummaryDto>();

            var customersCartItems = await cartItemQuery
                .Include(x => x.Product)
                    .ThenInclude(x => x!.Category)
                .Where(x => x.CartId == customersCart.Id)
                .ToListAsync();

            var result = new List<OrderSummaryDto>();

            foreach (var item in customersCartItems)
            {
                string? optionValueForProduct = null;

                if (item.ProductAttributeOptionId.HasValue)
                {
                    var option = await productAttributeOptionQuery
                        .FirstOrDefaultAsync(o => o.Id == item.ProductAttributeOptionId.Value);

                    optionValueForProduct = option?.Value;
                }

                result.Add(new OrderSummaryDto
                {
                    CartItemId = item.Id,
                    ProductId = item.ProductId,
                    Slug = item.Product!.Slug,
                    Name = item.Product.Name,
                    FirstPhotoUrl = item.Product.FirstPhotoUrl,
                    CategoryName = item.Product!.Category!.Name!,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    AttributeOptionValue = optionValueForProduct,
                    RegularPrice = item.Product.RegularPrice,
                    DiscountPrice = item.Product.DiscountPrice
                });

            }

            return result;
        }
    }

}
