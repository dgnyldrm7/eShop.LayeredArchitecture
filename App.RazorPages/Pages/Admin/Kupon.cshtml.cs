using App.Core.DTOs;
using App.Core.Entities.PromotionManagment;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces.Services.PromotionManagement;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.RazorPages.Pages
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "Admin")]
    public class KuponModel : PageModel
    {
        private readonly IAllCouponService _couponService;
        private readonly UserManager<AppUser> _userManager;

        public KuponModel(IAllCouponService couponService, UserManager<AppUser> userManager)
        {
            _couponService = couponService;
            _userManager = userManager;
        }

        [BindProperty]
        public CreateCouponDto NewCoupon { get; set; } = new();

        [BindProperty]
        public UpdateCouponDto UpdateCoupon { get;set; } = new();


        [BindProperty]
        public string? UsersEmail { get; set; }

        public List<Coupon> Coupons { get; private set; } = new();
        public List<UserCoupon> UserCoupons { get; private set; } = new();
        public List<UserCoupon> AssignedUserCoupons { get; private set; } = new();


        // GET ----------------------------------------------------
        public async Task<IActionResult> OnGet()
        {
            await LoadAllCoupons();

            await LoadAllAssignedCoupons();

            if (!string.IsNullOrEmpty(UsersEmail))
            {
                await LoadCouponsForUser(UsersEmail);
            }

            return Page();
        }


        // POST: Kullanýcýya Kupon Atama ------------------------------
        public async Task<IActionResult> OnPostAssign(int couponId)
        {
            if (string.IsNullOrEmpty(UsersEmail))
            {
                TempData["Message"] = "Kullanýcý emaili boþ olamaz.";
                return RedirectToPage();
            }

            var user = await _userManager.FindByEmailAsync(UsersEmail);
            if (user == null)
            {
                TempData["Message"] = "Kullanýcý bulunamadý.";
                return RedirectToPage();
            }

            var dto = new CreateCouponForUserDto
            {
                UserId = user.Id,
                CouponId = couponId
            };

            var result = await _couponService.CreateCuponForUser(dto);

            TempData["Message"] = result.Message;
            return RedirectToPage();
        }





        // POST: Yeni Kupon Ekle ---------------------------------
        public async Task<IActionResult> OnPostCreate()
        {
            if (!ModelState.IsValid)
            {
                await LoadAllCoupons();
                return Page();
            }

            var result = await _couponService.CreateCoupon(NewCoupon);
            return RedirectWithMessage(result.Message);
        }

        // POST: Kupon Sil ---------------------------------------
        public async Task<IActionResult> OnPostDelete(int id)
        {
            var success = await _couponService.DeleteCoupon(id);
            return RedirectWithMessage(success ? "Kupon silindi." : "Kupon bulunamadý.");
        }

        // POST: Kupon Güncelle ----------------------------------
        public async Task<IActionResult> OnPostUpdate(int id)
        {
            var isUpdate = await _couponService.UpdateCoupon(UpdateCoupon,id);
            return RedirectWithMessage(isUpdate ? "Kupon güncellendi." : "Kupon bulunamadý.");
        }


        // POST: Atanmýþ Kupon Sil ----------------------------------
        public async Task<IActionResult> OnPostRemoveAssigned(int id)
        {
            var result = await _couponService.RemovedAssignedCoupons(id);

            TempData["Message"] = result.Message;
            return RedirectToPage();
        }




        // Helper Methods ----------------------------------------
        private async Task LoadAllCoupons()
        {
            var allCoupons = await _couponService.GetAllCoupons();
            if (allCoupons.isSuccess && allCoupons.Data is List<Coupon> data)
            {
                Coupons = data;
            }
        }

        private async Task LoadCouponsForUser(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null) return;

            var usersCoupon = await _couponService.GetCouponsForCustomer(user.Id);

            if (usersCoupon.isSuccess && usersCoupon.Data is List<UserCoupon> forUser)
            {
                UserCoupons = forUser;
            }
        }

        private async Task LoadAllAssignedCoupons()
        {
            var allAssigned = await _couponService.GetAllAssignedCoupons();
            if (allAssigned.isSuccess && allAssigned.Data is List<UserCoupon> data)
            {
                AssignedUserCoupons = data;
            }
        }


        private IActionResult RedirectWithMessage(string message)
        {
            TempData["Message"] = message;
            return RedirectToPage();
        }
    }
}
