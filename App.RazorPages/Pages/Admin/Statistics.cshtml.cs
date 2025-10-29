using App.Core.DTOs;
using App.Services.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
    public class StatisticsModel : PageModel
    {
        private readonly StatisticsService statisticsService;
        public StatisticsModel(StatisticsService statisticsService)
        {
            this.statisticsService = statisticsService;
        }


        public int FavoriteCount { get; set; }
        public int CartItemCount { get; set; }
        public List<TopCustomersDto> TopCustomers { get; set; } = new();

        public async Task OnGetAsync()
        {
            FavoriteCount = await statisticsService.GetFavoriteCount();
            CartItemCount = await statisticsService.GetCartItemCount();
            TopCustomers = await statisticsService.GetTopCustomers();
        }
    }
}
