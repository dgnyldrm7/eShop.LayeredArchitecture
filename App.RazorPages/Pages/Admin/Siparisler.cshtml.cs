using App.Core.Entities.OrderManagment;
using App.Core.Enums;
using App.Core.Interfaces.Services.OrderManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace App.RazorPages.Pages.Admin
{
    [Authorize(AuthenticationSchemes = "AdminScheme")]
    public class SiparislerModel : PageModel
    {

        private readonly IOrderService orderService;
        private readonly IOrderItemService orderItemService;

        public SiparislerModel(IOrderService orderService, IOrderItemService orderItemService)
        {
            this.orderService = orderService;
            this.orderItemService = orderItemService;
        }

        [BindProperty]
        public int OrderId { get; set; }

        [BindProperty]
        public OrderStatus NewStatus { get; set; }

        public List<Order> Orders { get; set; }

        public Dictionary<int, List<OrderItem>> OrderItemsByOrderId { get; set; }

        public async Task OnGet()
        {
            var orders = await orderService.GetAllOrdersAsync();
            var orderItems = await orderItemService.GetAllOrderItemsAsync();

            OrderItemsByOrderId = orderItems
                .GroupBy(x => x.OrderId)
                .ToDictionary(g => g.Key, g => g.ToList());

            Orders = orders
                .OrderByDescending(x => x.CreatedAt)
                .ToList();

        }




        public async Task<IActionResult> OnPostUpdateStatusAsync()
        {
            var order = await orderService.GetOrderByIdAsync(OrderId);

            if (order == null)
            {
                return NotFound();
            }

            order.Status = NewStatus;

            await orderService.UpdateOrderAsync(order);

            TempData["StatusUpdated"] = $"Sipariþ durumu baþarýyla güncellendi.";


            return RedirectToPage(); // Yeniden yükle
        }

    }

}
