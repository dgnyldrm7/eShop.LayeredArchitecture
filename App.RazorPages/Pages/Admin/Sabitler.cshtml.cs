using App.Core.Entities;
using App.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace App.RazorPages.Pages.Admin
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
    public class SabitlerModel : PageModel
    {
        private readonly IExternalConstant externalConstant;

        private readonly ILogger<SabitlerModel> logger;

        public SabitlerModel(IExternalConstant externalConstant, ILogger<SabitlerModel> logger)
        {
            this.externalConstant = externalConstant;
            this.logger = logger;
        }

        public List<ExternalConstant> _ExternalConstants { get; set; } = new();

        [BindProperty]
        public ExternalConstant SelectedConstant { get; set; } = new();

        [BindProperty]
        public IFormFile? UploadImage { get; set; }

        public async Task OnGetAsync()
        {
            _ExternalConstants = await (await externalConstant.GetExternalConstantsQueryAsync()).ToListAsync();
        }

        public async Task<IActionResult> OnPostUpdateAsync()
        {
            if (!ModelState.IsValid)
            {
                logger.LogInformation("Model valid olmadý");

                return Page();
            }

            logger.LogInformation("Model valid oldu!");


            // Async sorgu ve FirstOrDefault
            var dbItem = await (await externalConstant.GetExternalConstantsQueryAsync())
                             .FirstOrDefaultAsync(x => x.Id == SelectedConstant.Id);

            logger.LogInformation("sorgu çekildi");

            if (dbItem != null)
            {
                dbItem.ContentText = SelectedConstant.ContentText;
                dbItem.Link = SelectedConstant.Link;
                dbItem.IsActive = SelectedConstant.IsActive;

                if (UploadImage != null && UploadImage.Length > 0)
                {
                    var fileName = Path.GetFileName(UploadImage.FileName);
                    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/siteimage");

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    var filePath = Path.Combine(uploadPath, fileName);
                    using var stream = new FileStream(filePath, FileMode.Create);
                    await UploadImage.CopyToAsync(stream);

                    dbItem.ImageUrl = fileName;
                }

                await externalConstant.UpdateExternalConstants(dbItem);
            }



            // Listeyi tekrar yükle
            _ExternalConstants = await (await externalConstant.GetExternalConstantsQueryAsync()).ToListAsync();

            // Modal'ýn güncellenen item ile tekrar açýlmasý için SelectedConstant'ý koru
            SelectedConstant = dbItem;

            return Page();
        }


    }
}
