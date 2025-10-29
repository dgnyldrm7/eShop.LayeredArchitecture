using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;

namespace App.Infrastructure.Iyzico
{
    public class IyzicoService
    {
        private readonly Options _options;

        public IyzicoService(Options options)
        {
            _options = new Options
            {
                ApiKey = "sandbox-nrVdXISX9rIxw1r2HqUwy5YWNapjFhJ3",
                SecretKey = "sandbox-R69TnyCBCuyc4A94GGTcI2y5oVmrirVS",
                BaseUrl = "https://sandbox-api.iyzipay.com"
            };
        }

        public async Task<Payment> MakeTestPayment()
        {
            CreatePaymentRequest request = new CreatePaymentRequest
            {
                Locale = Locale.TR.ToString(),
                ConversationId = "123456789",
                Price = "150",
                PaidPrice = "150",
                Currency = Currency.TRY.ToString(),
                Installment = 1,
                BasketId = "B67832",
                PaymentChannel = PaymentChannel.WEB.ToString(),
                PaymentGroup = PaymentGroup.PRODUCT.ToString()
            };

            request.PaymentCard = new PaymentCard
            {
                CardHolderName = "John Doe",
                CardNumber = "5528790000000008",
                ExpireMonth = "12",
                ExpireYear = "2030",
                Cvc = "123",
                RegisterCard = 0
            };

            request.Buyer = new Buyer
            {
                Id = "BY789",
                Name = "John",
                Surname = "Doe",
                GsmNumber = "+905350000000",
                Email = "john.doe@example.com",
                IdentityNumber = "74300864791",
                RegistrationAddress = "Adres",
                Ip = "85.34.78.112",
                City = "Istanbul",
                Country = "Turkey",
                ZipCode = "34732"
            };

            request.ShippingAddress = new Address
            {
                ContactName = "Jane Doe",
                City = "Istanbul",
                Country = "Turkey",
                Description = "Adres",
                ZipCode = "34742"
            };

            request.BillingAddress = request.ShippingAddress;

            request.BasketItems = new List<BasketItem>
        {
            new BasketItem
            {
                Id = "BI101",
                Name = "Telefon",
                Category1 = "Elektronik",
                ItemType = BasketItemType.PHYSICAL.ToString(),
                Price = "150"
            }
        };

            return await Payment.Create(request, _options);
        }

    }
}
