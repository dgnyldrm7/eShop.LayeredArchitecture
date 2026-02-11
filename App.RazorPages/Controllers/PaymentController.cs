using App.Core.DTOs;
using App.Services.Services;
using Microsoft.AspNetCore.Mvc;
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

        private readonly IWebHostEnvironment _env;
        public PaymentController(IWebHostEnvironment env, ILogger<PaymentController> logger)
        {
            _env = env;
            this.logger = logger;
        }

        private const string MerchantId = "641244";
        private const string MerchantKey = "ArLGNrhKG8Eo7Ep9";
        private const string MerchantSalt = "CQFJGDS9ZbXYbQgM";


        //canlıda olması lazım, istek atılacak!
        //private const string OkUrl = "https://morlido.com/basarili-odeme";
        private const string FailUrl = "https://morlido.com/odeme-hata";

        private string PaymentsFolderPath =>
            Path.Combine(_env.WebRootPath, "_payments");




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
        // 2) TEMP PAYMENT DATA KAYDET
        // ============================================
        [HttpPost("save-temp-payment")]
        public IActionResult SaveTempPayment([FromBody] TempPaymentDto dto)
        {
            logger.LogInformation("Saving temp payment. MerchantOid: {MerchantOid}", dto.MerchantOid);

            try
            {
                if (!Directory.Exists(PaymentsFolderPath))
                    Directory.CreateDirectory(PaymentsFolderPath);

                string filePath = Path.Combine(PaymentsFolderPath, dto.MerchantOid + ".json");

                System.IO.File.WriteAllText(filePath,
                    JsonConvert.SerializeObject(dto.PaymentData));

                logger.LogInformation("Temp payment saved successfully. Path: {Path}", filePath);

                return Ok(new { saved = true });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error saving temp payment. MerchantOid: {MerchantOid}", dto.MerchantOid);
                return StatusCode(500, "Temp payment save failed.");
            }
        }


        public class TempPaymentDto
        {
            public string MerchantOid { get; set; }
            public GeneralPaymentRequestDto PaymentData { get; set; }
        }


        // ============================================
        // 3) PAYTR CALLBACK – SİPARİŞ OLUŞTUR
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
                    logger.LogInformation("Payment successful. MerchantOid: {MerchantOid}", merchant_oid);

                    string filePath = Path.Combine(PaymentsFolderPath, merchant_oid + ".json");

                    if (!System.IO.File.Exists(filePath))
                    {
                        logger.LogError("Payment file not found! MerchantOid: {MerchantOid}", merchant_oid);
                        return Content("PAYMENT FILE NOT FOUND");
                    }

                    string json = System.IO.File.ReadAllText(filePath);

                    var request = JsonConvert.DeserializeObject<GeneralPaymentRequestDto>(json);

                    await generalPayment.PaymentTransactionAsync(
                        request.ShippingInfo,
                        request.TotalAmount,
                        request.SessionId,
                        request.CouponCode
                    );

                    logger.LogInformation("Payment transaction completed. MerchantOid: {MerchantOid}", merchant_oid);

                    System.IO.File.Delete(filePath);
                }
                else
                {
                    logger.LogWarning("Payment failed. MerchantOid: {MerchantOid}", merchant_oid);
                }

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
