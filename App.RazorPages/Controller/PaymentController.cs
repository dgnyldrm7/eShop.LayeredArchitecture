using App.Core.DTOs;
using App.Services.Services;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace App.RazorPages.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private const string MerchantId = "641244";
        private const string MerchantKey = "ArLGNrhKG8Eo7Ep9";
        private const string MerchantSalt = "CQFJGDS9ZbXYbQgM";


        //canlıda olması lazım, istek atılacak!
        private const string OkUrl = "https://localhost:7222/basarili-odeme";
        private const string FailUrl = "https://morlido.com/odeme-hata";

        private const string PaymentsFolder = "wwwroot/_payments";

        // ============================================
        // 1) TOKEN OLUŞTUR – PAYTR ÖDEME BAŞLAT
        // ============================================
        [HttpPost("paytr/create-payment")]
        public async Task<IActionResult> CreatePayment([FromBody] PaytrRequestDto model)
        {
            // Sanitize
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

        { "merchant_ok_url", OkUrl },
        { "merchant_fail_url", FailUrl },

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

            return Ok(new
            {
                merchant_oid = merchant_oid,
                paytr = new
                {
                    status = paytrStatus,
                    token = paytrToken
                }
            });
        }



        // ============================================
        // 2) TEMP PAYMENT DATA KAYDET
        // ============================================
        [HttpPost("save-temp-payment")]
        public IActionResult SaveTempPayment([FromBody] TempPaymentDto dto)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), PaymentsFolder);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, dto.MerchantOid + ".json");

            System.IO.File.WriteAllText(filePath, JsonConvert.SerializeObject(dto.PaymentData));

            return Ok(new { saved = true });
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
            var form = Request.Form;

            string status = form["status"];
            string merchant_oid = form["merchant_oid"];
            string total_amount = form["total_amount"];
            string received_hash = form["hash"];

            string hash_str = merchant_oid + MerchantSalt + status + total_amount;

            string generated_hash = Convert.ToBase64String(
                new HMACSHA256(Encoding.UTF8.GetBytes(MerchantKey))
                .ComputeHash(Encoding.UTF8.GetBytes(hash_str))
            );

            if (generated_hash != received_hash)
                return Content("PAYTR notification failed");

            if (status == "success")
            {
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), PaymentsFolder);
                string filePath = Path.Combine(folderPath, merchant_oid + ".json");

                if (!System.IO.File.Exists(filePath))
                    return Content("PAYMENT FILE NOT FOUND");

                string json = System.IO.File.ReadAllText(filePath);

                var request = JsonConvert.DeserializeObject<GeneralPaymentRequestDto>(json);

                await generalPayment.PaymentTransactionAsync(
                    request.ShippingInfo,
                    request.TotalAmount,
                    request.SessionId,
                    request.CouponCode
                );

                // 🔥 TEMP DOSYAYI SİL (en temizi)
                System.IO.File.Delete(filePath);
            }

            return Content("OK");
        }


        // ============================================
        // 4) MANUEL FİNALLEME (PAYTR CALLBACK GİBİ ÇALIŞSIN)
        // ============================================
        [HttpPost("finalize")]
        public async Task<IActionResult> FinalizePayment(
            [FromBody] dynamic body,
            [FromServices] GeneralPayment generalPayment)
        {
            try
            {
                string merchantOid = body.merchantOid;
                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), PaymentsFolder);
                string filePath = Path.Combine(folderPath, merchantOid + ".json");

                if (!System.IO.File.Exists(filePath))
                    return BadRequest(new { message = "Payment file not found" });

                string json = System.IO.File.ReadAllText(filePath);
                var request = JsonConvert.DeserializeObject<GeneralPaymentRequestDto>(json);

                var ok = await generalPayment.PaymentTransactionAsync(
                    request.ShippingInfo,
                    request.TotalAmount,
                    request.SessionId,
                    request.CouponCode
                );

                if (!ok)
                    return BadRequest(new { message = "PaymentTransactionAsync failed" });

                System.IO.File.Delete(filePath);

                return Ok(new { isSuccess = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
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
