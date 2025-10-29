using App.Core.DTOs;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.UserManagement;
using Microsoft.AspNetCore.Identity;

namespace App.Services.Services
{
    public class StatisticsService
    {
        private readonly IFavoriteService favoriteService;
        private readonly ICartItemService cartItemService;
        private readonly IOrderService orderService;


        private readonly UserManager<AppUser> userManager;

        public StatisticsService(IFavoriteService favoriteService, ICartItemService cartItemService, UserManager<AppUser> userManager, IOrderService orderService)
        {
            this.favoriteService = favoriteService;
            this.cartItemService = cartItemService;
            this.userManager = userManager;
            this.orderService = orderService;
        }



        public async Task<int> GetFavoriteCount()
        {
            return (await favoriteService.GetAllFavoritesForAdminAsync()).Count();
        }



        public async Task<int> GetCartItemCount()
        {
            return (await cartItemService.GetAllCartItemsAsync()).Count();
        }


        public async Task<List<TopCustomersDto>> GetTopCustomers()
        {
            var orders = await orderService.GetAllOrdersAsync();

            var grouped = orders
                .GroupBy(o => o.UserId)
                .Select(g => new
                {
                    UserId = g.Key,
                    OrderCount = g.Count(),
                })
                .OrderByDescending(x => x.OrderCount)
                .Take(5);

            var result = new List<TopCustomersDto>();

            foreach (var item in grouped)
            {
                var user = await userManager.FindByIdAsync(item.UserId);

                result.Add(new TopCustomersDto
                {
                    UserId = item.UserId,
                    UserName = user?.UserName ?? "Unknown",
                    Email = user?.Email ?? "-",
                    OrderCount = item.OrderCount,
                });
            }

            return result;
        }
    }
}
