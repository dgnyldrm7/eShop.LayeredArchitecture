using App.Core.Entities.OrderManagment;
using App.Persistance.DbContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Pages
{
    public class OrderSuccessModel : PageModel
    {
        private readonly AppDbContext _context;

        public OrderSuccessModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty(SupportsGet = true, Name = "merchant_oid")]
        public string? MerchantOid { get; set; }

        public bool IsOrderProcessed { get; set; } = false;
        public Order? Order { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            if (string.IsNullOrWhiteSpace(MerchantOid))
                return RedirectToPage("/Index");

            // 1. Önce işlemin durumunu kontrol et
            var tempSession = await _context.TempPaymentSessions
                .FirstOrDefaultAsync(x => x.MerchantOid == MerchantOid);

            if (tempSession == null)
                return RedirectToPage("/Index");

            IsOrderProcessed = tempSession.IsProcessed;

            // 2. Eğer işlem tamamlandıysa asıl sipariş verilerini çek
            if (IsOrderProcessed)
            {
                Order = await _context.orders
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                    .Include(o => o.Shipping)
                    .Include(o => o.Payment)
                    .FirstOrDefaultAsync(o => o.Shipping.TrackingNumber == MerchantOid);
            }

            return Page();
        }
    }
}