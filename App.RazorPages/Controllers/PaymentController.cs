using App.Core.DTOs;
using App.Core.Entities.OrderManagment;
using App.Persistance.DbContext;
using App.Services.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // DbContext işlemleri için
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace App.RazorPages.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly ILogger<PaymentController> logger;
        private readonly AppDbContext _context; // Veritabanı context'ini enjekte ettik

        // IWebHostEnvironment (dosya sistemi) kaldırıldı, yerine veritabanı geldi
        public PaymentController(ILogger<PaymentController> logger, AppDbContext context)
        {
            this.logger = logger;
            _context = context;
        }

        private const string MerchantId = "641244";
        private const string MerchantKey = "ArLGNrhKG8Eo7Ep9";
        private const string MerchantSalt = "CQFJGDS9ZbXYbQgM";

        // private const string OkUrl = "https://morlido.com/basarili-odeme";
        private const string FailUrl = "https://morlido.com/hatali-odeme";


        // ============================================
        // 1) TOKEN OLUŞTUR – PAYTR ÖDEME BAŞLAT
        // ============================================
        [HttpPost("paytr/create-payment")]
        public async Task<IActionResult> CreatePayment([FromBody] PaytrRequestDto model)
        {
            logger.LogInformation("CreatePayment started. Email: {Email}, Amount: {Amount}",
                model?.Email, model?.Amount);

            try
            {
                model.Email = model.Email?.Trim() ?? "";
                model.UserName = model.UserName?.Trim() ?? "";
                model.UserAddress = model.UserAddress?.Trim() ?? "";
                model.UserPhone = model.UserPhone?.Trim() ?? "";
                model.Basket = model.Basket?.Trim() ?? "[]";

                string test_mode = "0";
                int payment_amount = (int)Math.Round(model.Amount * 100, MidpointRounding.AwayFromZero);
                string merchant_oid = Guid.NewGuid().ToString("N");

                string user_ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                if (string.IsNullOrEmpty(user_ip) || user_ip == "::1")
                    user_ip = "127.0.0.1";

                logger.LogInformation("Payment OID generated: {MerchantOid}, IP: {IP}", merchant_oid, user_ip);

                string user_basket = Convert.ToBase64String(
                    Encoding.UTF8.GetBytes(model.Basket)
                );

                string hash_str =
                    MerchantId +
                    user_ip +
                    merchant_oid +
                    model.Email +
                    payment_amount +
                    user_basket +
                    model.NoInstallment +
                    model.MaxInstallment +
                    model.Currency +
                    test_mode +
                    MerchantSalt;

                string token = Convert.ToBase64String(
                    new HMACSHA256(Encoding.UTF8.GetBytes(MerchantKey))
                    .ComputeHash(Encoding.UTF8.GetBytes(hash_str))
                );

                string okUrlWithOid = $"https://morlido.com/basarili-odeme?merchant_oid={merchant_oid}";

                var data = new Dictionary<string, string>
                {
                    { "merchant_id", MerchantId },
                    { "user_ip", user_ip },
                    { "merchant_oid", merchant_oid },
                    { "email", model.Email },
                    { "user_name", model.UserName },
                    { "user_address", model.UserAddress },
                    { "user_phone", model.UserPhone },
                    { "payment_amount", payment_amount.ToString() },
                    { "user_basket", user_basket },
                    { "paytr_token", token },
                    { "merchant_ok_url", okUrlWithOid },
                    { "merchant_fail_url", FailUrl },
                    { "merchant_notify_url", "https://morlido.com/api/payment/paytr/callback" },
                    { "debug_on", "1" },
                    { "test_mode", test_mode },
                    { "no_installment", model.NoInstallment.ToString() },
                    { "max_installment", model.MaxInstallment.ToString() },
                    { "currency", model.Currency },
                    { "timeout_limit", "30" },
                    { "lang", "tr" }
                };

                using var client = new HttpClient();
                var response = await client.PostAsync(
                    "https://www.paytr.com/odeme/api/get-token",
                    new FormUrlEncodedContent(data)
                );

                var rawJson = await response.Content.ReadAsStringAsync();
                var parsed = Newtonsoft.Json.Linq.JObject.Parse(rawJson);

                string paytrStatus = parsed["status"]?.ToString();
                string paytrToken = parsed["token"]?.ToString();

                logger.LogInformation("PayTR response received. Status: {Status}, MerchantOid: {MerchantOid}",
                    paytrStatus, merchant_oid);

                return Ok(new
                {
                    merchant_oid,
                    paytr = new
                    {
                        status = paytrStatus,
                        token = paytrToken
                    }
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error occurred while creating PayTR payment.");
                return StatusCode(500, "Payment initialization failed.");
            }
        }

        // ============================================
        // 2) TEMP PAYMENT DATA KAYDET (DB'YE YAZILDI)
        // ============================================
        [HttpPost("save-temp-payment")]
        public async Task<IActionResult> SaveTempPayment([FromBody] TempPaymentDto dto)
        {
            logger.LogInformation("Saving temp payment to DB. MerchantOid: {MerchantOid}", dto.MerchantOid);

            try
            {
                var tempSession = new TempPaymentSession
                {
                    MerchantOid = dto.MerchantOid,
                    PaymentDataJson = JsonConvert.SerializeObject(dto.PaymentData),
                    SessionId = dto.PaymentData.SessionId,
                    IsProcessed = false,
                    CreatedDate = DateTime.UtcNow.AddHours(3) 
                };

                await _context.TempPaymentSessions.AddAsync(tempSession);
                await _context.SaveChangesAsync();

                logger.LogInformation("Temp payment saved successfully to DB. MerchantOid: {MerchantOid}", dto.MerchantOid);

                return Ok(new { saved = true });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error saving temp payment to DB. MerchantOid: {MerchantOid}", dto.MerchantOid);
                return StatusCode(500, "Temp payment save failed.");
            }
        }

        public class TempPaymentDto
        {
            public string MerchantOid { get; set; }
            public GeneralPaymentRequestDto PaymentData { get; set; }
        }

        // ============================================
        // 3) PAYTR CALLBACK – SİPARİŞ OLUŞTUR (IDEMPOTENCY EKLENDİ)
        // ============================================
        [HttpPost("paytr/callback")]
        public async Task<IActionResult> Callback([FromServices] GeneralPayment generalPayment)
        {
            logger.LogInformation("PayTR callback received.");

            try
            {
                var form = Request.Form;

                string status = form["status"];
                string merchant_oid = form["merchant_oid"];
                string total_amount = form["total_amount"];
                string received_hash = form["hash"];

                logger.LogInformation("Callback data. MerchantOid: {MerchantOid}, Status: {Status}, Amount: {Amount}",
                    merchant_oid, status, total_amount);

                string hash_str = merchant_oid + MerchantSalt + status + total_amount;

                string generated_hash = Convert.ToBase64String(
                    new HMACSHA256(Encoding.UTF8.GetBytes(MerchantKey))
                    .ComputeHash(Encoding.UTF8.GetBytes(hash_str))
                );

                if (generated_hash != received_hash)
                {
                    logger.LogWarning("Hash validation failed! MerchantOid: {MerchantOid}", merchant_oid);
                    return Content("PAYTR notification failed");
                }

                if (status == "success")
                {
                    logger.LogInformation("Payment successful from PayTR. Checking DB... MerchantOid: {MerchantOid}", merchant_oid);

                    // 1. Veritabanından İlgili Kaydı Bul (Dosya okumak yerine)
                    var tempSession = await _context.TempPaymentSessions
                        .FirstOrDefaultAsync(x => x.MerchantOid == merchant_oid);

                    if (tempSession == null)
                    {
                        logger.LogError("Payment DB record not found! MerchantOid: {MerchantOid}", merchant_oid);
                        return Content("PAYMENT RECORD NOT FOUND");
                    }

                    // 2. IDEMPOTENCY KONTROLÜ! (İşlem zaten yapıldıysa tekrar oluşturma)
                    if (tempSession.IsProcessed)
                    {
                        logger.LogWarning("IDEMPOTENCY TRIGGERED: Payment already processed! Ignoring duplicate request. MerchantOid: {MerchantOid}", merchant_oid);
                        return Content("OK"); // PayTR'ye OK dönüyoruz ki bi daha istek atmasın
                    }

                    // 3. Veriyi JSON'dan Modele Çevir
                    var request = JsonConvert.DeserializeObject<GeneralPaymentRequestDto>(tempSession.PaymentDataJson);

                    // 4. Asıl Sipariş Metodunu Çalıştır
                    bool result = await generalPayment.PaymentTransactionAsync(
                        request.ShippingInfo,
                        request.TotalAmount,
                        request.SessionId,
                        request.CouponCode,
                        merchant_oid
                    );

                    // 5. İşlem Tamamlandı Olarak İşaretle (SİLME YOK, UPDATE VAR)
                    if (result)
                    {
                        tempSession.IsProcessed = true;
                        await _context.SaveChangesAsync();
                        logger.LogInformation("Payment transaction completed and marked as processed. MerchantOid: {MerchantOid}", merchant_oid);
                    }
                    else
                    {
                        logger.LogError("GeneralPayment returned false! Transaction failed for MerchantOid: {MerchantOid}", merchant_oid);
                    }
                }
                else
                {
                    logger.LogWarning("Payment failed. MerchantOid: {MerchantOid}", merchant_oid);
                }

                // PayTR sistemine her halükarda OK dönmeliyiz ki bildirimi durdursun.
                return Content("OK");
            }
            catch (Exception ex)
            {
                logger.LogCritical(ex, "Critical error in PayTR callback.");
                return StatusCode(500);
            }
        }
    }

    public class PaytrRequestDto
    {
        public string Email { get; set; }
        public string UserName { get; set; }
        public string UserAddress { get; set; }
        public string UserPhone { get; set; }

        public decimal Amount { get; set; }
        public string Basket { get; set; }

        public int NoInstallment { get; set; } = 1;
        public int MaxInstallment { get; set; } = 0;
        public string Currency { get; set; } = "TL";
    }
}