using App.Core.Entities.OrderManagment;
using App.Core.Enums;
using App.Core.Interfaces.Services.OrderManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.Services.UserManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Infrastructure.User;
using Microsoft.EntityFrameworkCore;

namespace App.Services.Services
{
    public class GeneralPayment
    {
        private readonly UserService _userService;
        private readonly ICartService _cartService;
        private readonly ICartItemService _cartItemService;
        private readonly IOrderService _orderService;
        private readonly IOrderItemService _orderItemService;
        private readonly IShippingService _shippingService;
        private readonly ITransactionService _transactionService;
        private readonly IPaymentService _paymentService;
        private readonly ICouponService _couponService;
        private readonly IUnitOfWork unitOfWork;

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
            IOrderItemService orderItemService)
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
        }

        //Sipariş almaya hazır service!
        public async Task<bool> PaymentTransactionAsync()
        {
            var user = await _userService.GetCurrentUserAsync();

            if (user == null)
                return false;

            var cartQuery = await _cartService.GetQueryableCartsAsync();

            var cartItems = await cartQuery
                .Where(c => c.UserId == user.Id)
                .SelectMany(c => c.CartItems!.Select(ci => new
                {
                    ci.Quantity,
                    Product = ci.Product!
                }))
                .ToListAsync();

            if (!cartItems.Any())
                return false;

            var totalAmount = cartItems.Sum(cI => cI.Quantity * cI.Product.RegularPrice);

            await using var transaction = await unitOfWork.BeginTransactionAsync();
            try
            {
                // 1. Order oluşturuyoruz, PaymentId ve ShippingId null bırakıyoruz
                var order = new App.Core.Entities.OrderManagment.Order
                {
                    UserId = user.Id,
                    Status = OrderStatus.Pending,
                    TotalAmount = totalAmount,
                    OrderDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow,
                    PaymentId = null,
                    ShippingId = null
                };

                await _orderService.AddOrderAsync(order);
                await unitOfWork.SaveChangesAsync();

                // 2. OrderItem'ları ekle
                foreach (var item in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        ProductPrice = item.Product.RegularPrice,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _orderItemService.AddOrderItemAsync(orderItem);
                }
                await unitOfWork.SaveChangesAsync();

                // 3. Payment oluştur
                var payment = new Payment
                {
                    OrderId = order.Id,
                    PaymentMethod = PaymentMethod.CreditCard,
                    Status = PaymentStatus.Success,
                    PaymentDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };
                await _paymentService.AddPaymentAsync(payment);
                await unitOfWork.SaveChangesAsync();

                // 4. Shipping oluştur
                var shipping = new Shipping
                {
                    CompanyName = "formdanGelecek",
                    TrackingNumber = Guid.NewGuid().ToString(),
                    OrderId = order.Id,
                    Address = "formdanGelecek",
                    City = "formdanGelecek",
                    ZipCode = "formdanGelecek",
                    ShippingDate = DateTime.UtcNow,
                    DeliveryDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };
                await _shippingService.AddShippingAsync(shipping);
                await unitOfWork.SaveChangesAsync();

                // 5. Order nesnesine PaymentId ve ShippingId ata ve güncelle
                order.PaymentId = payment.Id;
                order.ShippingId = shipping.Id;

                await _orderService.UpdateOrderAsync(order);
                await unitOfWork.SaveChangesAsync();

                // 6. Transaction oluştur
                var newTransaction = new Transaction
                {
                    PaymentId = payment.Id,
                    Amount = totalAmount,
                    TransactionDate = DateTime.UtcNow,
                    Status = TransactionStatus.Success,
                    CreatedAt = DateTime.UtcNow
                };
                await _transactionService.AddTransactionAsync(newTransaction);
                await unitOfWork.SaveChangesAsync();

                // 7. Payment nesnesine TransactionId ata ve güncelle
                payment.TransactionId = newTransaction.Id;
                await _paymentService.UpdatePaymentAsync(payment);
                await unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();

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
