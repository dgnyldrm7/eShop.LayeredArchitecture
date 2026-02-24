using App.Core.DTOs;
using App.Services.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.RazorPages.Controllers
{
    [Route("api/generalpayment")]
    [ApiController]
    public class GeneralPaymentController : ControllerBase
    {
        private readonly GeneralPayment _generalPayment;
        private readonly ILogger<GeneralPaymentController> _logger;

        public GeneralPaymentController(
            GeneralPayment generalPayment,
            ILogger<GeneralPaymentController> logger)
        {
            _generalPayment = generalPayment;
            _logger = logger;
        }

        /// <summary>
        /// Ödeme işlemini başlatır (Login + Guest)
        /// </summary>
        /// <returns></returns>
        [HttpPost("checkout")]

        public async Task<IActionResult> CheckoutAsync([FromBody] GeneralPaymentRequestDto model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        isSuccess = false,
                        message = "Gönderilen model geçersiz.",
                        errors = ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage)
                    });

                // Guest için session zorunlu
                if (string.IsNullOrWhiteSpace(model.SessionId))
                    return BadRequest(new
                    {
                        isSuccess = false,
                        message = "SessionId zorunludur (guest user için)."
                    });

                bool state = await _generalPayment.PaymentTransactionAsync(
                    shippingInputModelDto: model.ShippingInfo,
                    totalPriceFromCheckout: model.TotalAmount,
                    sessionId: model.SessionId,
                    couponCode: model.CouponCode,
                    null,
                    userId: model.UserId                    
                );

                if (!state)
                {
                    return Ok(new
                    {
                        isSuccess = false,
                        message = "Ödeme sırasında bir hata oluştu."
                    });
                }

                return Ok(new
                {
                    isSuccess = true,
                    message = "Ödeme başarıyla tamamlandı."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GeneralPaymentController → Checkout hata");
                return StatusCode(500, new
                {
                    isSuccess = false,
                    message = "Sunucu hatası oluştu."
                });
            }
        }
    }
}
