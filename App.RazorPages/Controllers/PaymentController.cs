using App.Core.DTOs;
using App.Core.Entities.OrderManagment;
using App.Infrastructure.User;
using App.Persistance.DbContext;
using App.Services.Services;
using Microsoft.AspNetCore.Http.HttpResults;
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
        private readonly UserService userService;

        // IWebHostEnvironment (dosya sistemi) kaldırıldı, yerine veritabanı geldi
        public PaymentController(ILogger<PaymentController> logger, AppDbContext context, UserService userService)
        {
            this.logger = logger;
            _context = context;
            this.userService = userService;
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


                //KENDİ KODUMUZU KULLANALIM!
                string? loggedInUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;


                if (paytrStatus == "success" && model.PaymentData != null)
                {

                    model.PaymentData.UserId = loggedInUserId;

                    model.PaymentData.TrackingNumber = merchant_oid; // OID'yi atıyoruz
                    var tempSession = new TempPaymentSession
                    {
                        MerchantOid = merchant_oid,
                        PaymentDataJson = JsonConvert.SerializeObject(model.PaymentData),
                        SessionId = model.PaymentData.SessionId ?? Guid.NewGuid().ToString(),
                        IsProcessed = false,
                        CreatedDate = DateTime.UtcNow.AddHours(3)
                    };

                    await _context.TempPaymentSessions.AddAsync(tempSession);
                    await _context.SaveChangesAsync();
                }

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
        // 2) PAYTR CALLBACK – SİPARİŞ OLUŞTUR (IDEMPOTENCY EKLENDİ)
        // ============================================
        [HttpPost("paytr/callback")]
        [IgnoreAntiforgeryToken]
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

                    // 1 & 2. ATOMİK KONTROL (Çifte isteği veritabanı kilidi ile engeller)
                    var affectedRows = await _context.TempPaymentSessions
                        .Where(x => x.MerchantOid == merchant_oid && !x.IsProcessed)
                        .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsProcessed, true));

                    if (affectedRows == 0)
                    {
                        // Etkilenen satır 0 ise; ya böyle bir kayıt hiç yoktur ya da IsProcessed zaten true yapılmıştır (başka bir istek tarafından).
                        logger.LogWarning("IDEMPOTENCY TRIGGERED: Payment already processed or not found. MerchantOid: {MerchantOid}", merchant_oid);
                        return Content("OK"); // PayTR'ye her halükarda OK dönüyoruz
                    }

                    // 3. Veriyi JSON'dan Modele Çevir (Artık kaydın bize ait ve tekil işlem olduğundan eminiz)
                    var tempSession = await _context.TempPaymentSessions
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.MerchantOid == merchant_oid);

                    var request = JsonConvert.DeserializeObject<GeneralPaymentRequestDto>(tempSession.PaymentDataJson);

                    bool result = false;

                    if (request.IsQuickBuy && request.ProductId.HasValue)
                    {
                        // Birim fiyatı toplamdan türet (Veya DTO'dan direkt al)
                        decimal unitPrice = (request.TotalAmount ?? 0) / (request.Quantity ?? 1);

                        result = await generalPayment.QuickPaymentTransactionAsync(
                            request.ShippingInfo,
                            request.ProductId.Value,
                            request.Quantity ?? 1,
                            request.ProductAttributeOptionId,
                            unitPrice,
                            request.UserId,
                            request.SessionId,
                            request.CouponCode,
                            merchant_oid
                        );
                    }
                    else
                    {
                        result = await generalPayment.PaymentTransactionAsync(
                            request.ShippingInfo,
                            request.TotalAmount,
                            request.SessionId,
                            request.CouponCode,
                            merchant_oid,
                            request.UserId
                        );
                    }

                    if (!result)
                    {
                        // Başarısız olursa logla ve gerekirse IsProcessed geri çekilebilir (Manuel müdahale için)
                        logger.LogError("Transaction failed for OID: {MerchantOid}", merchant_oid);
                        await _context.TempPaymentSessions
                            .Where(x => x.MerchantOid == merchant_oid)
                            .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsProcessed, false));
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
                return Content("OK");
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

        public GeneralPaymentRequestDto PaymentData { get; set; }
    }
}