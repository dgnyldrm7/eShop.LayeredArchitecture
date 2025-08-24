using App.Core.DTOs;
using App.Core.Entities.PromotionManagment;
using App.Core.Entities.UserManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.ProductManagement;
using App.Core.Interfaces.Services.PromotionManagement;
using App.Core.Interfaces.UnitOfWork;
using App.Core.Result;
using App.Infrastructure.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Services.Services
{
    public class AllCouponService : IAllCouponService
    {
        private readonly IGenericRepository<Coupon> genericRepository;
        private readonly IProductService productService;
        private readonly UserManager<AppUser> userManager;

        private readonly ILogger<AllCouponService> logger;
        private readonly IUnitOfWork unitOfWork;

        private readonly UserService userService;

        //Constructor
        public AllCouponService(IGenericRepository<Coupon> genericRepository, IProductService productService, UserManager<AppUser> userManager, ILogger<AllCouponService> logger, IUnitOfWork unitOfWork, UserService userService)
        {
            this.genericRepository = genericRepository;
            this.productService = productService;
            this.userManager = userManager;
            this.logger = logger;
            this.unitOfWork = unitOfWork;
            this.userService = userService;
        }

        public async Task<ServiceResult> CreateCoupon(CreateCouponDto createCouponDto)
        {
            if (createCouponDto == null || string.IsNullOrWhiteSpace(createCouponDto.Code))
            {
                return ServiceResult.FailResult("Kupon bilgileri eksik!");
            }

            if (createCouponDto.EndDate <= createCouponDto.StartDate)
            {
                return ServiceResult.FailResult("Bitiş tarihi, başlangıç tarihinden büyük olmalıdır!");
            }

            var newCoupon = new Coupon
            {
                Code = createCouponDto.Code.Trim(),
                DiscountAmount = Convert.ToDecimal(createCouponDto.DiscountAmount),
                UsageLimit = createCouponDto.UsageLimit,
                UsedCount = 0, // yeni kupon her zaman sıfırdan başlar
                IsActive = createCouponDto.IsActive,
                StartDate = createCouponDto.StartDate,
                EndDate = createCouponDto.EndDate
            };

            genericRepository.Add(newCoupon);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Kupon başarıyla oluşturuldu!", newCoupon);
        }



        /// <summary>
        /// Bu method sayesinde ilgili couponu silme işlemi yapar.
        /// </summary>
        /// <param name="couponId"></param>
        /// <returns></returns>
        public async Task<bool> DeleteCoupon(int couponId)
        {
            Coupon? hasCoupon = await genericRepository.GetByIdAsync(couponId);

            if(hasCoupon == null)
            {
                logger.LogInformation("Coupon geçersiz!");
                return false;
            }

            genericRepository.Delete(hasCoupon.Id);

            await unitOfWork.SaveChangesAsync();

            logger.LogInformation("Coupon başarılı bir şekilde silindi!");

            return true;
        }



        /// <summary>
        /// Kuponun süresi bitmiş mi kontrol eder.
        /// </summary>
        public async Task<ServiceResult> ExpiredCouponForCustomer(string couponName)
        {
            var coupon = await (await genericRepository.GetQueryable())
                .FirstOrDefaultAsync(c => c.Code == couponName);

            if (coupon == null)
                return ServiceResult.FailResult("Kupon bulunamadı!");

            if (coupon.EndDate < DateTime.UtcNow || !coupon.IsActive)
                return ServiceResult.SuccessResult("Kupon süresi dolmuş!", true);

            return ServiceResult.SuccessResult("Kupon geçerli!", false);
        }

        /// <summary>
        /// Admin için tüm sistemdeki tüm kuponları listeler!
        /// </summary>
        /// <returns></returns>
        public async Task<ServiceResult> GetAllCoupons()
        {
            var allCoupons = await (await genericRepository.GetQueryable())
                .ToListAsync();

            return ServiceResult.SuccessResult("Başarılı", allCoupons);
        }

        /// <summary>
        /// Müşteri için geçerli kuponları döner.
        /// </summary>
        public async Task<ServiceResult> GetCouponsForCustomer(string customerId)
        {
            var user = await userManager.FindByIdAsync(customerId);

            if (user == null)
                return ServiceResult.FailResult("Müşteri bulunamadı!");

            var coupons = await (await genericRepository.GetQueryable())
                .Where(c => c.IsActive &&
                            c.StartDate <= DateTime.UtcNow &&
                            c.EndDate >= DateTime.UtcNow &&
                            c.UsageLimit > c.UsedCount) //Burayı detaylı düşün!
                .ToListAsync();

            return ServiceResult.SuccessResult("Geçerli kuponlar listelendi.", coupons);
        }

        /// <summary>
        /// Kupon güncelleme
        /// </summary>
        public async Task<bool> UpdateCoupon(int couponId)
        {
            var coupon = await genericRepository.GetByIdAsync(couponId);
            if (coupon == null)
                return false;

            //BURAYI DA GÜNCELLE!

            // TODO: Dışarıdan gelen DTO ile update etmen gerek
            coupon.IsActive = !coupon.IsActive; // örnek toggle

            genericRepository.Update(coupon);
            await unitOfWork.SaveChangesAsync();
            return true;
        }



        /// <summary>
        /// Müşteri kuponu kullanmaya çalıştığında devreye girerrr
        /// </summary>
        public async Task<ServiceResult> UseCouponForCustomer(string couponName)
        {
            if (string.IsNullOrEmpty(couponName))
                return ServiceResult.FailResult("coupon, boş girilemez!");

            var coupon = await (await genericRepository.GetQueryable())
                .FirstOrDefaultAsync(c => c.Code == couponName);

            if (coupon == null)
                return ServiceResult.FailResult("Kupon bulunamadı!");

            if (!coupon.IsActive)
                return ServiceResult.FailResult("Kupon aktif değil!");

            if (coupon.EndDate < DateTime.UtcNow)
                return ServiceResult.FailResult("Kupon süresi dolmuş!");

            if (coupon.UsedCount >= coupon.UsageLimit)
                return ServiceResult.FailResult("Kupon kullanım limiti dolmuş!");

            coupon.UsedCount++;



            genericRepository.Update(coupon);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Kupon başarıyla kullanıldı!", coupon);
        }

        /// <summary>
        /// Müşterinin daha önce kullandığı kuponları döner
        /// </summary>
        public async Task<ServiceResult> UsedCouponForCustomer(string couponName)
        {
            var coupon = await (await genericRepository.GetQueryable())
                .FirstOrDefaultAsync(c => c.Code == couponName);

            if (coupon == null)
                return ServiceResult.FailResult("Kupon bulunamadı!");

            if (coupon.UsedCount == 0)
                return ServiceResult.SuccessResult("Bu kupon hiç kullanılmamış.", null);

            return ServiceResult.SuccessResult("Bu kupon daha önce kullanılmış.", coupon);
        }
    }
}
