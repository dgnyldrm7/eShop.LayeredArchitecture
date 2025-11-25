using App.Core.Entities.OrderManagment;
using App.Core.Enums;
using App.Core.Interfaces.Services.Attributes;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.UnitOfWork;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Pages.Admin
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
    public class SiparislerModel : PageModel
    {

        private readonly IOrderService orderService;
        private readonly IOrderItemService orderItemService;

        private readonly IProductAttributeValue productAttributeValue;
        private readonly IProductAttributeOption productAttributeOption;


        private readonly IUnitOfWork unitOfWork;

        public SiparislerModel(IOrderService orderService, IOrderItemService orderItemService, IProductAttributeValue productAttributeValue, IProductAttributeOption productAttributeOption, IUnitOfWork unitOfWork)
        {
            this.orderService = orderService;
            this.orderItemService = orderItemService;
            this.productAttributeValue = productAttributeValue;
            this.productAttributeOption = productAttributeOption;
            this.unitOfWork = unitOfWork;
        }

        [BindProperty]
        public int OrderId { get; set; }

        [BindProperty]
        public OrderStatus NewStatus { get; set; }


        public List<Order> Orders { get; set; }
        public Dictionary<int, List<OrderItem>> OrderItemsByOrderId { get; set; }
        public Dictionary<int, Dictionary<int, List<string>>> ProductAttributesByOrderItemId { get; set; } = new();


        public async Task OnGet()
        {

            var orders = await (await orderService.GetOrderQueryAsync())
               .Include(o => o.AppUser)
               .Include(o => o.Shipping)
               .ToListAsync();

            Orders = orders.OrderByDescending(x => x.CreatedAt).ToList();

            var allOrderItems = await orderItemService.GetAllOrderItemsAsync();
            OrderItemsByOrderId = allOrderItems
                .GroupBy(x => x.OrderId)
                .ToDictionary(g => g.Key, g => g.ToList());


            foreach (var item in allOrderItems)
            {
                string? attributeValue = null;

                if (item.SelectedProductAttributeOptionId.HasValue)
                {
                    var option = await (await productAttributeOption.GetAttributeOptionQueryableAsync())
                                      .FirstOrDefaultAsync(x => x.Id == item.SelectedProductAttributeOptionId.Value);

                    if (option != null)
                        attributeValue = option.Value;
                }

                if (!ProductAttributesByOrderItemId.ContainsKey(item.OrderId))
                    ProductAttributesByOrderItemId[item.OrderId] = new Dictionary<int, List<string>>();

                // ProductId yerine OrderItemId kullan
                ProductAttributesByOrderItemId[item.OrderId][item.Id] = attributeValue != null
                    ? new List<string> { attributeValue }
                    : new List<string>();
            }


        }


        public string GetOrderCustomerName(Order order)
        {
            if (!string.IsNullOrEmpty(order.UserId) && order.AppUser != null)
                return order.AppUser.Email;

            // Guest sipariþ
            return order.Shipping?.Email ?? "Misafir Kullanýcý";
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

            await unitOfWork.SaveChangesAsync();


            TempData["StatusUpdated"] = $"Sipariþ durumu baþarýyla güncellendi.";


            return RedirectToPage(); // Yeniden yükle
        }




        /*
         * KÜTÜPHANE ÝSMÝ: dotnet add package ClosedXML
         * 
         * 
         * 
         * uý:


        <div class="modal-footer">
            <form method="post" asp-page-handler="ExportToExcel" asp-route-orderId="@order.Id">
                <button type="submit" class="btn btn-success">
                    ?? Excel Çýktýsý Al
                </button>
            </form>
            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Kapat</button>
        </div>

         * 
        public async Task<IActionResult> OnPostExportToExcelAsync(int orderId)
        {
            var order = await orderService.GetOrderByIdAsync(orderId);
            if (order == null) return NotFound();

            var items = await orderItemService.GetOrderItemsByOrderIdAsync(orderId);

            using var workbook = new ClosedXML.Excel.XLWorkbook();
            var worksheet = workbook.Worksheets.Add($"Sipariþ-{order.Id}");

            // Baþlýklar
            worksheet.Cell(1, 1).Value = "Ürün Adý";
            worksheet.Cell(1, 2).Value = "Adet";
            worksheet.Cell(1, 3).Value = "Birim Fiyat";
            worksheet.Cell(1, 4).Value = "Toplam";
            worksheet.Row(1).Style.Font.Bold = true;

            // Satýrlarý doldur
            int row = 2;
            foreach (var item in items)
            {
                worksheet.Cell(row, 1).Value = item.Product!.Name;
                worksheet.Cell(row, 2).Value = item.Quantity;
                worksheet.Cell(row, 3).Value = item.ProductPrice;
                worksheet.Cell(row, 4).Value = item.Quantity * item.ProductPrice;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Seek(0, SeekOrigin.Begin);

            var fileName = $"Siparis-{order.Id}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
        */


    }

}
