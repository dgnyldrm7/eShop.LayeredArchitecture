using App.Core.DTOs;
using App.Core.Result;
using App.Core.Interfaces.Services.PromotionManagement;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace App.RazorPages.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CouponController : ControllerBase
    {
        private readonly IAllCouponService _allCouponService;

        public CouponController(IAllCouponService allCouponService)
        {
            _allCouponService = allCouponService;
        }

        // ------------------------------------------------------------
        //  1) Tüm Kuponları Listele (ADMIN)
        // ------------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAllCoupons()
        {
            var result = await _allCouponService.GetAllCoupons();
            return Ok(result);
        }

        // ------------------------------------------------------------
        //  2) Kupon ID'ye göre getir
        // ------------------------------------------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCouponById(int id)
        {
            var result = await _allCouponService.GetCouponById(id);

            if (!result.isSuccess)
                return NotFound(result);

            return Ok(result);
        }

        // ------------------------------------------------------------
        //  3) Yeni Kupon Oluştur (ADMIN)
        // ------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> CreateCoupon([FromBody] CreateCouponDto dto)
        {
            var result = await _allCouponService.CreateCoupon(dto);
            return Ok(result);
        }

        // ------------------------------------------------------------
        //  4) Kupon Güncelle (ADMIN)
        // ------------------------------------------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCoupon(int id, [FromBody] UpdateCouponDto dto)
        {
            var success = await _allCouponService.UpdateCoupon(dto, id);
            if (!success)
                return NotFound(ServiceResult.FailResult("Kupon bulunamadı."));

            return Ok(ServiceResult.SuccessResult("Kupon güncellendi."));
        }

        // ------------------------------------------------------------
        //  5) Kupon Sil (ADMIN)
        // ------------------------------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCoupon(int id)
        {
            var success = await _allCouponService.DeleteCoupon(id);

            if (!success)
                return NotFound(ServiceResult.FailResult("Silinecek kupon bulunamadı."));

            return Ok(ServiceResult.SuccessResult("Kupon başarıyla silindi."));
        }

        // ------------------------------------------------------------
        //  6) Kupon kontrolü (Login & Misafir)
        // ------------------------------------------------------------
        // Ürün sepetine geçmeden önce kuponun geçerli olup olmadığını öğrenmek için
        // /api/coupon/check?code=HEDIYE10
        [HttpGet("check")]
        public async Task<IActionResult> CheckCoupon([FromQuery] string code)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            string? sessionId = HttpContext.Session.Id;

            var result = await _allCouponService.CheckCouponForCustomer(code, userId ?? "");

            return Ok(result);
        }

        // ------------------------------------------------------------
        //  7) Kuponu tüket / kullan
        // ------------------------------------------------------------
        [HttpPost("use")]
        public async Task<IActionResult> UseCoupon([FromQuery] string code)
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            string? sessionId = HttpContext.Session.Id;

            var result = await _allCouponService.ConsumeCouponAsync(code, userId, sessionId);

            return Ok(result);
        }

        // ------------------------------------------------------------
        //  8) Kullanıcıya özel kupon ata
        // ------------------------------------------------------------
        [HttpPost("assign")]
        public async Task<IActionResult> AssignCoupon([FromBody] CreateCouponForUserDto dto)
        {
            var result = await _allCouponService.CreateCuponForUser(dto);
            return Ok(result);
        }

        // ------------------------------------------------------------
        //  9) Kullanıcıya atanmış kuponları listele (ADMIN)
        // ------------------------------------------------------------
        [HttpGet("assigned")]
        public async Task<IActionResult> GetAssignedCoupons()
        {
            var result = await _allCouponService.GetAllAssignedCoupons();
            return Ok(result);
        }

        // ------------------------------------------------------------
        // 10) Kullanıcıya atanmış kuponu kaldır
        // ------------------------------------------------------------
        [HttpDelete("assigned/{assignedId}")]
        public async Task<IActionResult> RemoveAssignedCoupon(int assignedId)
        {
            var result = await _allCouponService.RemovedAssignedCoupons(assignedId);
            return Ok(result);
        }

        // ------------------------------------------------------------
        // 11) Müşteriye uygun kuponları getir
        // ------------------------------------------------------------
        [HttpGet("customer")]
        public async Task<IActionResult> GetCouponsForCustomer()
        {
            string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized(ServiceResult.FailResult("Giriş yapılmamış."));

            var result = await _allCouponService.GetCouponsForCustomer(userId);
            return Ok(result);
        }
    }
}
