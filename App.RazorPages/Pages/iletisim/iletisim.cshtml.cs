using App.Core.Entities.SellerManagment;
using App.Core.Interfaces.Services.SellerManagement;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace App.RazorPages.Pages.iletisim
{
    public class iletisimModel : PageModel
    {
        private readonly IContactService _contactService;

        public iletisimModel(IContactService contactService)
        {
            _contactService = contactService;
        }


        [BindProperty]
        public ContactForm Form { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            // Form verilerini iþleme
            var contact = new Contact
            {
                Name = Form.Name,
                Email = Form.Email,
                Message = Form.Message
            };

            await _contactService.AddContactAsync(contact);

            TempData["Message"] = "Mesajýnýz baþarýyla gönderildi.";
            return RedirectToPage(); // Sayfayý yenile
        }

        public class ContactForm
        {
            [Required(ErrorMessage = "Adýnýzý giriniz")]
            public string Name { get; set; }

            [Required(ErrorMessage = "Email adresinizi giriniz")]
            [EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Mesajýnýzý yazýnýz")]
            public string Message { get; set; }
        }
    }
}
