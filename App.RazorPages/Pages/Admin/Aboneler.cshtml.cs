using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Result;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages.Admin
{
    public class AbonelerModel : PageModel
    {
        private readonly ISubscriberService _subscriberService;

        public AbonelerModel(ISubscriberService subscriberService)
        {
            _subscriberService = subscriberService;
        }

        public List<Subscriber>? Subscribers { get; set; }
        public string? Message { get; set; }
        public bool IsSuccess { get; set; }

        public async Task OnGet()
        {
            var result = await _subscriberService.GetAllSubscribersAsync();

            IsSuccess = result.isSuccess;
            Message = result.Message;

            if (result.isSuccess)
            {
                Subscribers = (List<Subscriber>?)result.Data;
            }
        }
    }
}
