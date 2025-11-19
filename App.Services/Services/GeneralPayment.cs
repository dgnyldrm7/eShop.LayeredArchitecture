using App.Core.DTOs;
using App.Core.Entities.OrderManagment;
using App.Core.Entities.PromotionManagment;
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
        private readonly ICouponService _couponService;
        private readonly IUnitOfWork unitOfWork;

        private readonly ILogger<GeneralPayment> _logger;

        public GeneralPayment(
            UserService userService,
            ICartService cartService,
            IOrderService orderService,
            IShippingService shippingService,
            ITransactionService transactionService,
            IPaymentService paymentService,
            ICouponService couponService,
            IUnitOfWork unitOfWork,
            ICartItemService cartItemService,
            IOrderItemService orderItemService,
            OrderMail orderMail,
            ILogger<GeneralPayment> logger)
        {
            _userService = userService;
            _cartService = cartService;
            _orderService = orderService;
            _shippingService = shippingService;
            _transactionService = transactionService;
            _paymentService = paymentService;
            _couponService = couponService;
            this.unitOfWork = unitOfWork;
            _cartItemService = cartItemService;
            _orderItemService = orderItemService;
            this.orderMail = orderMail;
            _logger = logger;
        }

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

                //Müşterinin cart'ı da silelim
                await _cartService.DeleteCartAsync(user.Id);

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

    }
}
