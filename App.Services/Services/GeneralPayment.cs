using App.Core.DTOs;
using App.Core.Entities.OrderManagment;
using App.Core.Entities.PromotionManagment;
using App.Core.Entities.UserManagment;
using App.Core.Enums;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Infrastructure.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Services.Services
{
    public class GeneralPayment
    {
        private readonly UserService _userService;
        private readonly OrderMail orderMail;
        private readonly ICartService _cartService;
        private readonly ICartItemService _cartItemService;
        private readonly IOrderService _orderService;
        private readonly IOrderItemService _orderItemService;
        private readonly IShippingService _shippingService;
        private readonly ITransactionService _transactionService;
        private readonly IPaymentService _paymentService;
        private readonly IAllCouponService allCouponService;
        private readonly IUnitOfWork unitOfWork;

        private readonly ILogger<GeneralPayment> _logger;

        public GeneralPayment(
            UserService userService,
            ICartService cartService,
            IOrderService orderService,
            IShippingService shippingService,
            ITransactionService transactionService,
            IPaymentService paymentService,
            IUnitOfWork unitOfWork,
            ICartItemService cartItemService,
            IOrderItemService orderItemService,
            OrderMail orderMail,
            ILogger<GeneralPayment> logger,
            IAllCouponService allCouponService)
        {
            _userService = userService;
            _cartService = cartService;
            _orderService = orderService;
            _shippingService = shippingService;
            _transactionService = transactionService;
            _paymentService = paymentService;
            this.unitOfWork = unitOfWork;
            _cartItemService = cartItemService;
            _orderItemService = orderItemService;
            this.orderMail = orderMail;
            _logger = logger;
            this.allCouponService = allCouponService;
        }


        /*
        //Sipariş almaya hazır service!
        public async Task<bool> PaymentTransactionAsync(ShippingInputModelDto shippingInputModelDto, decimal? totalPriceFromCheckout)
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null) return false;

            //queries
            var cartQuery = await _cartService.GetQueryableCartsAsync();
            var cartItemQuery = await _cartItemService.GetQueryableCartItemsAsync();

            //customer's cart
            var customersCart = await cartQuery
                .Include(x => x.CartItems)
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            if (customersCart == null) return false;

            var customersCartItems = await cartItemQuery
                .Where(x => x.CartId == customersCart!.Id)
                .Include(x => x.Product)
                .ToListAsync();

            if (!customersCartItems.Any()) return false;

            decimal totalAmount = totalPriceFromCheckout.HasValue
                ? totalPriceFromCheckout.Value
                : customersCartItems.Sum(cI => cI.TotalPrice);

            await using var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {
                // 1. Sipariş oluştur
                var order = new App.Core.Entities.OrderManagment.Order
                {
                    UserId = user.Id,
                    Status = OrderStatus.Pending,
                    TotalAmount = totalAmount,
                    OrderDate = DateTime.UtcNow.AddHours(3),
                    CreatedAt = DateTime.UtcNow.AddHours(3),
                    PaymentId = null,
                    ShippingId = null
                };

                await _orderService.AddOrderAsync(order);

                await unitOfWork.SaveChangesAsync();

                // 2. Sipariş kalemlerini ekle
                foreach (var item in customersCartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.Product!.Id,
                        Quantity = item.Quantity,
                        ProductPrice = item.UnitPrice,
                        CreatedAt = DateTime.UtcNow.AddHours(3),
                        SelectedProductAttributeOptionId = item.ProductAttributeOptionId
                    };

                    await _orderItemService.AddOrderItemAsync(orderItem);
                }

                await unitOfWork.SaveChangesAsync();

                // 3. Transaction'ı oluştur
                var newTransaction = new Transaction
                {
                    Amount = totalAmount,
                    TransactionDate = DateTime.UtcNow.AddHours(3),
                    Status = TransactionStatus.Success,
                    CreatedAt = DateTime.UtcNow.AddHours(3),
                };
                await _transactionService.AddTransactionAsync(newTransaction);

                await unitOfWork.SaveChangesAsync();

                // 4. Payment oluştur (TransactionId ile birlikte)
                var payment = new Payment
                {
                    OrderId = order.Id,
                    PaymentMethod = Enum.Parse<PaymentMethod>(shippingInputModelDto.PaymentMethod),
                    Status = PaymentStatus.Success,
                    PaymentDate = DateTime.UtcNow.AddHours(3),
                    CreatedAt = DateTime.UtcNow.AddHours(3),
                    TransactionId = newTransaction.Id
                };
                await _paymentService.AddPaymentAsync(payment);

                await unitOfWork.SaveChangesAsync();

                newTransaction.PaymentId = payment.Id;

                await _transactionService.UpdateTransactionAsync(newTransaction);

                await unitOfWork.SaveChangesAsync();

                // 5. Shipping oluştur
                var shipping = new Shipping
                {
                    CompanyName = "formdanSeçilecek",
                    TrackingNumber = Guid.NewGuid().ToString(),
                    OrderId = order.Id,
                    Address = shippingInputModelDto.Address1,
                    Address2 = shippingInputModelDto.Address2,
                    CustomerName = shippingInputModelDto.FirstName,
                    CustomerLastName = shippingInputModelDto.LastName,
                    Email = shippingInputModelDto.Email,
                    PhoneNumber = shippingInputModelDto.Phone,
                    City = shippingInputModelDto.City,
                    ZipCode = shippingInputModelDto.ZipCode,
                    State = shippingInputModelDto.State,
                    ShippingDate = DateTime.UtcNow.AddHours(3),
                    DeliveryDate = DateTime.UtcNow.AddHours(3),
                    CreatedAt = DateTime.UtcNow.AddHours(3)
                };
                await _shippingService.AddShippingAsync(shipping);

                await unitOfWork.SaveChangesAsync();

                order.PaymentId = payment.Id;

                order.ShippingId = shipping.Id;

                await _orderService.UpdateOrderAsync(order);

                await unitOfWork.SaveChangesAsync();

                //SİPARİŞ OLUŞTURULDU MAİLİ GÖNDERİYORUZ!
                var orderDetailsHtml = @"
                    <table style='width:100%; border-collapse: collapse; margin-top: 20px; font-family: Arial, sans-serif;'>
                        <thead>
                            <tr style='background-color: #f2f2f2;'>
                                <th style='border: 1px solid #ddd; padding: 8px; text-align: left;'>Ürün</th>
                                <th style='border: 1px solid #ddd; padding: 8px; text-align: center;'>Adet</th>
                                <th style='border: 1px solid #ddd; padding: 8px; text-align: right;'>Birim Fiyat</th>
                                <th style='border: 1px solid #ddd; padding: 8px; text-align: right;'>Toplam</th>
                            </tr>
                        </thead>
                        <tbody>";


                foreach (var item in customersCartItems)
                {
                    var productName = item.Product!.Name;
                    var quantity = item.Quantity;
                    var unitPrice = item.UnitPrice;
                    var totalPrice = item.TotalPrice;
                    var imageUrl = !string.IsNullOrEmpty(item.Product.FirstPhotoUrl)
                        ? "/" + item.Product.FirstPhotoUrl.TrimStart('/')
                        : "https://via.placeholder.com/60";



                    orderDetailsHtml += $@"
                                <tr>
                                    <td style='border: 1px solid #ddd; padding: 8px; display: flex; align-items: center; gap: 10px;'>
                                        <img src='{imageUrl}' alt='Ürün Resmi' width='60' height='60' style='border: 1px solid #ccc; border-radius: 4px;' />
                                        <span style='color: #ffffff;'>{productName}</span>
                                    </td>
                                    <td style='border: 1px solid #ddd; padding: 8px; text-align: center; color: #ffffff;'>{quantity}</td>
                                    <td style='border: 1px solid #ddd; padding: 8px; text-align: right; color: #ffffff;'>{unitPrice:C2}</td>
                                    <td style='border: 1px solid #ddd; padding: 8px; text-align: right; color: #ffffff;'>{totalPrice:C2}</td>
                                </tr>";
                                }
                                orderDetailsHtml += @"
                            </tbody>
                        </table>";




                var mailState = await orderMail.SendOrderInfoEmailAsync(
                    toEmail: user.Email!,
                    userFullName: $"{user.FirstName} {user.LastName}",
                    orderNumber: order.Shipping!.TrackingNumber,
                    orderDate: order.OrderDate,
                    totalAmount: totalPriceFromCheckout ?? order.TotalAmount,
                    orderDetailsHtml: orderDetailsHtml
                );

                if(mailState)
                {
                    _logger.LogInformation("Mail, gönderildi! - Methodun içersinde giriş yaptı!");
                }
                else
                {
                    _logger.LogInformation("Mail, gönderilemedi!");
                }

                await transaction.CommitAsync();

                //Müşterinin cartItemlerini silelim
                foreach (var item in customersCartItems)
                {
                    await _cartItemService.DeleteCartItemAsync(item.Id);
                }

                //Müşterinin cart'ı da silelim -> BURAYI SESSİONID YE GÖRE TEKRAR DÜZENLE!
                //await _cartService.DeleteCartAsync(user.Id);

                await unitOfWork.SaveChangesAsync();




                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata mesajı => " + ex.ToString());

                await transaction.RollbackAsync();

                return false;
            }
        }
        */


        public async Task<bool> PaymentTransactionAsync
        (
        ShippingInputModelDto shippingInputModelDto,
        decimal? totalPriceFromCheckout,
        string? sessionId, // Guest checkout için zorunlu!
        string? couponCode
            )
        {
            // =========================================================
            // 1) KULLANICIYI BUL + GUEST MI LOGIN MI AYIRT ET
            // =========================================================
            var user = await _userService.GetCurrentUserAsync(); // -> null
            bool isGuest = user == null;
            string? userId = user?.Id;

            _logger.LogInformation(
                  "Payment başladı | IsGuest: {IsGuest} | UserId: {UserId} | SessionId: {SessionId} | Coupon: {Coupon}",
                  isGuest,
                  userId,
                  sessionId,
                  couponCode
              );

            // SessionId yoksa CartService üzerinden üret
            if (isGuest && string.IsNullOrWhiteSpace(sessionId))
                throw new Exception("Guest checkout için sessionId zorunludur.");

            // =========================================================
            // 2) CART’I AL (CartService'in doğru yöntemi ile)
            // =========================================================
            var customersCart = await _cartService.GetCurrentCartAsync(userId, sessionId);

            if (customersCart == null || customersCart.CartItems == null || !customersCart.CartItems.Any())
            {
                _logger.LogWarning(
                       "Payment iptal | Cart bulunamadı veya boş | UserId: {UserId} | SessionId: {SessionId}",
                       userId,
                       sessionId
                   );
                return false;
            }

            // Cart item’ları include edilmiş şekilde al
            var cartItemQuery = await _cartItemService.GetQueryableCartItemsAsync();
            
            var customersCartItems = await cartItemQuery
                .Where(x => x.CartId == customersCart.Id)
                .Include(x => x.Product)
                .ToListAsync();

            if (!customersCartItems.Any())
                return false;

            decimal totalAmount = totalPriceFromCheckout ?? customersCartItems.Sum(ci => ci.TotalPrice);

            await using var transaction = await unitOfWork.BeginTransactionAsync();

            try
            {
                // =========================================================
                // 3) ORDER OLUŞTUR
                // =========================================================
                var order = new App.Core.Entities.OrderManagment.Order
                {
                    UserId = userId,                       // login kullanıcı
                    SessionId = isGuest ? sessionId : null, // guest müşteri
                    Status = OrderStatus.Pending,
                    TotalAmount = totalAmount,
                    InvoiceType = 0, //Default fatura tipini şimdilik bireysel yapıyoruz!
                    OrderDate = DateTime.UtcNow.AddHours(3),
                    CreatedAt = DateTime.UtcNow.AddHours(3)
                };

                await _orderService.AddOrderAsync(order);
                await unitOfWork.SaveChangesAsync();

                _logger.LogInformation(
                    "Order oluşturuldu | OrderId: {OrderId} | UserId: {UserId} | SessionId: {SessionId}",
                    order.Id,
                    userId,
                    sessionId
                );

                // =========================================================
                // 4) ORDER ITEMS
                // =========================================================
                foreach (var item in customersCartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.Product!.Id,
                        Quantity = item.Quantity,
                        ProductPrice = item.UnitPrice,
                        SelectedProductAttributeOptionId = item.ProductAttributeOptionId,
                        CreatedAt = DateTime.UtcNow.AddHours(3)
                    };

                    await _orderItemService.AddOrderItemAsync(orderItem);
                }

                await unitOfWork.SaveChangesAsync();

                // =========================================================
                // 5) TRANSACTION
                // =========================================================
                var newTransaction = new Transaction
                {
                    Amount = totalAmount,
                    TransactionDate = DateTime.UtcNow.AddHours(3),
                    Status = TransactionStatus.Success,
                    CreatedAt = DateTime.UtcNow.AddHours(3)
                };

                await _transactionService.AddTransactionAsync(newTransaction);
                await unitOfWork.SaveChangesAsync();

                // =========================================================
                // 6) PAYMENT
                // =========================================================
                var payment = new Payment
                {
                    OrderId = order.Id,
                    PaymentMethod = PaymentMethod.PayTR,
                    Status = PaymentStatus.Success,
                    PaymentDate = DateTime.UtcNow.AddHours(3),
                    CreatedAt = DateTime.UtcNow.AddHours(3),
                    TransactionId = newTransaction.Id
                };


                await _paymentService.AddPaymentAsync(payment);
                await unitOfWork.SaveChangesAsync();

                newTransaction.PaymentId = payment.Id;
                await _transactionService.UpdateTransactionAsync(newTransaction);
                await unitOfWork.SaveChangesAsync();

                _logger.LogInformation(
                    "Payment tamamlandı | OrderId: {OrderId} | PaymentId: {PaymentId} | TransactionId: {TransactionId}",
                    order.Id,
                    payment.Id,
                    newTransaction.Id
                );

                // =========================================================
                // 7) SHIPPING
                // =========================================================
                var shipping = new Shipping
                {
                    CompanyName = "formdanSeçilecek",
                    TrackingNumber = Guid.NewGuid().ToString(),
                    OrderId = order.Id,
                    AddressHeaderName = shippingInputModelDto.AddressHeaderName,
                    AddressFullName = shippingInputModelDto.AddressFullName,
                    CustomerName = shippingInputModelDto.FirstName,
                    CustomerLastName = shippingInputModelDto.LastName,
                    Email = shippingInputModelDto.Email,
                    PhoneNumber = shippingInputModelDto.Phone,
                    City = shippingInputModelDto.City,
                    ZipCode = shippingInputModelDto.ZipCode,
                    State = shippingInputModelDto.State,
                    Neighborhood = shippingInputModelDto.Neighborhood,
                    IdentityNumber = shippingInputModelDto.IdentityNumber,
                    CargoNumber = "ptttrackCodeTEST",
                    ShippingDate = DateTime.UtcNow.AddHours(3),
                    DeliveryDate = DateTime.UtcNow.AddHours(3),
                    CreatedAt = DateTime.UtcNow.AddHours(3)
                };

                await _shippingService.AddShippingAsync(shipping);
                await unitOfWork.SaveChangesAsync();

                order.PaymentId = payment.Id;
                order.ShippingId = shipping.Id;

                await _orderService.UpdateOrderAsync(order);
                await unitOfWork.SaveChangesAsync();


                // =========================================================
                // 8) CUPON TÜKETME
                // =========================================================
                if (!string.IsNullOrWhiteSpace(couponCode))
                {
                    if (userId != null)
                        await allCouponService.ConsumeCouponAsync(couponCode, userId, null);
                    else
                        await allCouponService.ConsumeCouponAsync(couponCode, null, sessionId);
                }


                // =============================================
                // SİPARİŞ OLUŞTURULDU MAİLİ (Login + Guest)
                // =============================================

                // HTML aynı şekilde hazırlanıyor
                var orderDetailsHtml = @"
                <table style='width:100%; border-collapse: collapse; margin-top: 20px; font-family: Arial, sans-serif;'>
                    <thead>
                        <tr style='background-color: #f2f2f2;'>
                            <th style='border: 1px solid #ddd; padding: 8px; text-align: left;'>Ürün</th>
                            <th style='border: 1px solid #ddd; padding: 8px; text-align: center;'>Adet</th>
                            <th style='border: 1px solid #ddd; padding: 8px; text-align: right;'>Birim Fiyat</th>
                            <th style='border: 1px solid #ddd; padding: 8px; text-align: right;'>Toplam</th>
                        </tr>
                    </thead>
                    <tbody>";

                foreach (var item in customersCartItems)
                {
                    var productName = item.Product!.Name;
                    var quantity = item.Quantity;
                    var unitPrice = item.UnitPrice;
                    var totalPrice = item.TotalPrice;

                    var imageUrl = !string.IsNullOrEmpty(item.Product.FirstPhotoUrl)
                        ? "/" + item.Product.FirstPhotoUrl.TrimStart('/')
                        : "https://via.placeholder.com/60";

                    orderDetailsHtml += $@"
                    <tr style='background-color:#222; color:#fff;'>
                        <td style='border: 1px solid #444; padding: 8px;'>
                            <table cellpadding='0' cellspacing='0'>
                                <tr>
                                    <td width='60'>
                                        <img src='https://morlido.com{imageUrl}' 
                                             alt='Ürün' 
                                             width='60' 
                                             height='60' 
                                             style='border: 1px solid #666; border-radius: 4px;' />
                                    </td>
                                    <td style='padding-left:10px; font-size:14px; color:#fff;'>
                                        {productName}
                                    </td>
                                </tr>
                            </table>
                        </td>

                        <td style='border: 1px solid #444; padding: 8px; text-align:center; color:#fff;'>{quantity}</td>

                        <td style='border: 1px solid #444; padding: 8px; text-align:right; color:#fff;'>{unitPrice:C2}</td>

                        <td style='border: 1px solid #444; padding: 8px; text-align:right; color:#fff;'>{totalPrice:C2}</td>
                    </tr>";

                }

                orderDetailsHtml += @"</tbody></table>";


                // =============================================
                // EMAIL ADRESİNİ BELİRLE (LOGIN / GUEST)
                // =============================================
                // Login ise => user.Email
                // Guest ise => shippingInputModelDto.Email
                string targetEmail =
                    user != null
                        ? user.Email!                          // Login kullanıcı
                        : shippingInputModelDto.Email!;        // Guest checkout kullanıcı


                string targetFullName =
                    user != null
                        ? $"{user.FirstName} {user.LastName}"
                        : $"{shippingInputModelDto.FirstName} {shippingInputModelDto.LastName}";


                // =============================================
                // MAİL GÖNDER
                // =============================================
                var mailState = await orderMail.SendOrderInfoEmailAsync(
                    toEmail: targetEmail,
                    userFullName: targetFullName,
                    orderNumber: order.Shipping!.TrackingNumber,
                    orderDate: order.OrderDate,
                    totalAmount: totalPriceFromCheckout ?? order.TotalAmount,
                    orderDetailsHtml: orderDetailsHtml
                );

                if (mailState)
                    _logger.LogInformation("Sipariş maili başarıyla gönderildi.");
                else
                    _logger.LogInformation("Sipariş maili gönderilemedi.");

                // =========================================================
                // 9) TRANSACTION COMMIT
                // =========================================================
                await transaction.CommitAsync();

                _logger.LogInformation(
                    "Transaction commit edildi | OrderId: {OrderId}",
                    order.Id
                );

                // =========================================================
                // 10) CART SİL (UserId + SessionId)
                // =========================================================
                await _cartService.DeleteCartAsync(userId, sessionId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Payment işleminde hata oluştu.");

                _logger.LogError(
                    ex,
                    "Payment HATASI | UserId: {UserId} | SessionId: {SessionId} | Coupon: {Coupon}",
                    userId,
                    sessionId,
                    couponCode
                );

                await transaction.RollbackAsync();

                return false;
            }
        }


    }
}
