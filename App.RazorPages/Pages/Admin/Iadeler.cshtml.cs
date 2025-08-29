using App.Core.Entities.ReturnManagment;
using App.Core.Enums;
using App.Core.Interfaces.Services.ReturnRequestManagment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
    public class IadelerModel : PageModel
    {
        private readonly IReturnRequestService returnRequestService;

        public IadelerModel(IReturnRequestService returnRequestService)
        {
            this.returnRequestService = returnRequestService;
        }

        public IEnumerable<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>();

        public async Task OnGetAsync()
        {
            ReturnRequests = await returnRequestService.GetAllReturnRequestsAsync();
        }

        public async Task<IActionResult> OnPostApproveAsync(int id)
        {
            var request = await returnRequestService.GetReturnRequestByIdAsync(id);
            if (request == null) return NotFound();

            request.Status = ReturnStatus.Approved;
            request.ApprovedDate = DateTime.UtcNow;

            await returnRequestService.UpdateReturnRequestAsync(request);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRejectAsync(int id, string? note)
        {
            var request = await returnRequestService.GetReturnRequestByIdAsync(id);
            if (request == null) return NotFound();

            request.Status = ReturnStatus.Rejected;
            request.AdminNote = note;

            await returnRequestService.UpdateReturnRequestAsync(request);
            return RedirectToPage();
        }

        // Yeni eklenen handlerlar
        public async Task<IActionResult> OnPostInShippingAsync(int id)
        {
            var request = await returnRequestService.GetReturnRequestByIdAsync(id);
            if (request == null) return NotFound();

            request.Status = ReturnStatus.InShipping;

            await returnRequestService.UpdateReturnRequestAsync(request);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostReceivedAsync(int id)
        {
            var request = await returnRequestService.GetReturnRequestByIdAsync(id);
            if (request == null) return NotFound();

            request.Status = ReturnStatus.Received;

            await returnRequestService.UpdateReturnRequestAsync(request);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRefundedAsync(int id)
        {
            var request = await returnRequestService.GetReturnRequestByIdAsync(id);
            if (request == null) return NotFound();

            request.Status = ReturnStatus.Refunded;

            await returnRequestService.UpdateReturnRequestAsync(request);
            return RedirectToPage();
        }

        public string GetReturnStatusText(ReturnStatus status)
        {
            return status switch
            {
                ReturnStatus.Pending => "Beklemede",
                ReturnStatus.Approved => "Onaylandý",
                ReturnStatus.Rejected => "Reddedildi",
                ReturnStatus.InShipping => "Kargoda",
                ReturnStatus.Received => "Ýncelemede",
                ReturnStatus.Refunded => "Para Ýadesi",
                _ => "Bilinmiyor"
            };
        }
    }
}
