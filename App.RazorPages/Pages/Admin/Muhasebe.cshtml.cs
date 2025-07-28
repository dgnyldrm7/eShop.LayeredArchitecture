using App.Core.Entities.OrderManagment;
using App.Core.Enums;
using App.Core.Interfaces.Services.OrderManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace App.RazorPages.Pages.Admin
{
    [Authorize(AuthenticationSchemes = "AdminScheme")]
    public class MuhasebeModel : PageModel
    {
        private readonly IOrderService _orderService;

        public MuhasebeModel(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public decimal KesinlesmisGelir { get; set; }
        public decimal TahminiHakediþ { get; set; }

        public List<Order> Orders { get; set; }

        public async Task OnGet()
        {
            Orders = (await _orderService.GetAllOrdersAsync()).ToList();

            KesinlesmisGelir = Orders
                .Where(o => o.Status == OrderStatus.Delivered)
                .Sum(o => o.TotalAmount);

            TahminiHakediþ = Orders
                .Where(o => o.Status != OrderStatus.Delivered)
                .Sum(o => o.TotalAmount);
        }
    }
}
