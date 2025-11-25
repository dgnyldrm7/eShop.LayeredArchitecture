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
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace App.Services.Services
{
    public class AllCouponService : IAllCouponService
    {
        private readonly IGenericRepository<Coupon> genericRepository;
        private readonly IGenericRepository<UserCoupon> genericRepositoryForUserCoupon;
        private readonly IProductService productService;
        private readonly UserManager<AppUser> userManager;
        private readonly IUserCoupon userCoupon;

        private readonly ILogger<AllCouponService> logger;
        private readonly IUnitOfWork unitOfWork;

        private readonly UserService userService;

        //Constructor
        public AllCouponService(IGenericRepository<Coupon> genericRepository, IProductService productService, UserManager<AppUser> userManager, ILogger<AllCouponService> logger, IUnitOfWork unitOfWork, UserService userService, IUserCoupon userCoupon, IGenericRepository<UserCoupon> genericRepositoryForUserCoupon)
        {
            this.genericRepository = genericRepository;
            this.productService = productService;
            this.userManager = userManager;
            this.logger = logger;
            this.unitOfWork = unitOfWork;
            this.userService = userService;
            this.userCoupon = userCoupon;
            this.genericRepositoryForUserCoupon = genericRepositoryForUserCoupon;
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
                EndDate = createCouponDto.EndDate,
                SellerId = 1
            };

            genericRepository.Add(newCoupon);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Kupon başarıyla oluşturuldu!", newCoupon);
        }

        //Login yapmış kullanıcıya kupon atama işlemi
        public async Task<ServiceResult> CreateCuponForUser(CreateCouponForUserDto createCouponForUserDto)
        {
            if (createCouponForUserDto == null)
                return ServiceResult.FailResult("DTO null olamaz.");

            var couponResult = await GetCouponById(createCouponForUserDto.CouponId);
            if (!couponResult.isSuccess || couponResult.Data == null)
                return ServiceResult.FailResult("Kupon bulunamadı.");

            var coupon = couponResult.Data;

            var user = await userManager
                .Users
                .FirstOrDefaultAsync(x => x.Id == createCouponForUserDto.UserId);

            if (user == null)
                return ServiceResult.FailResult("Kullanıcı bulunamadı.");

            bool alreadyExists = await (await userCoupon.GetOrderQueryAsync())
                .AnyAsync(x => x.UserId == createCouponForUserDto.UserId && x.CouponId == createCouponForUserDto.CouponId);


            if (alreadyExists)
                return ServiceResult.FailResult("Bu kullanıcıya zaten aynı kupon atanmış.");

            bool alreadyAssignedToSomeone = await (await userCoupon.GetOrderQueryAsync())
                .AnyAsync(x => x.CouponId == createCouponForUserDto.CouponId);

            if (alreadyAssignedToSomeone)
                return ServiceResult.FailResult("Bu kupon zaten başka bir kullanıcıya atanmış!");

            var newCouponForUser = new UserCoupon
            {
                UserId = createCouponForUserDto.UserId,
                CouponId = createCouponForUserDto.CouponId,
                AssignedDate = DateTime.UtcNow,
                IsUsed = false,
            };

            genericRepositoryForUserCoupon.Add(newCouponForUser);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Kupon başarılı bir şekilde atandı", newCouponForUser);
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
        /// Müşterilere atanmış özel atanmış kuponları görüntüler
        /// </summary>
        /// <returns></returns>
        public async Task<ServiceResult> GetAllAssignedCoupons()
        {
            var result = await (await genericRepositoryForUserCoupon.GetQueryable())
                .Include(uc => uc.AppUser)
                .Include(uc => uc.Coupon)
                .ToListAsync();


            if (result == null || !result.Any())
            {
                return ServiceResult.FailResult("Atanmış kupon listesi bulunmamaktadır.");
            }

            return ServiceResult.SuccessResult("Sonuç başarılı", result.ToList());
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
        /// Kuponı id'sine göre getleme işlemidir!
        /// </summary>
        /// <param name="couponId"></param>
        /// <returns></returns>
        public async Task<ServiceResult<Coupon>> GetCouponById(int couponId)
        {
            var coupon = await genericRepository.GetByIdAsync(couponId);

            if (coupon == null)
            {
                return ServiceResult<Coupon>.FailResult("Kupon bulunamadı.");
            }

            return ServiceResult<Coupon>.SuccessResult("Kupon bulundu", coupon);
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

        public async Task<ServiceResult> RemovedAssignedCoupons(int userCouponId)
        {
            if (userCouponId <= 0)
                return ServiceResult.FailResult("Geçersiz kupon Id.");

            var assignedCoupon = await genericRepositoryForUserCoupon.GetByIdAsync(userCouponId);
            if (assignedCoupon == null)
                return ServiceResult.FailResult("Atanmış kupon bulunamadı.");

            genericRepositoryForUserCoupon.Delete(assignedCoupon.Id);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Atanmış kupon başarıyla silindi.");
        }


        /// <summary>
        /// Kupon güncelleme
        /// </summary>
        public async Task<bool> UpdateCoupon(UpdateCouponDto updateCouponDto, int couponId)
        {
            var coupon = await genericRepository.GetByIdAsync(couponId);
            if (coupon == null)
                return false;

            coupon.Code = updateCouponDto.Code;
            coupon.DiscountAmount = updateCouponDto.DiscountAmount;
            coupon.IsActive = updateCouponDto.IsActive;
            coupon.UsageLimit = updateCouponDto.UsageLimit;
            coupon.StartDate = updateCouponDto.StartDate;
            coupon.EndDate = updateCouponDto.EndDate;


            genericRepository.Update(coupon);

            await unitOfWork.SaveChangesAsync();

            return true;
        }



        public async Task<ServiceResult> CheckCouponForCustomer(string couponName, string userId)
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
                return ServiceResult.FailResult("Kupon kullanım süresi dolmuş!");

            if (coupon.UsedCount >= coupon.UsageLimit)
                return ServiceResult.FailResult("Kupon kullanım limiti dolmuş!");

            var assignedUser = await (await userCoupon.GetOrderQueryAsync())
                .FirstOrDefaultAsync(uc => uc.CouponId == coupon.Id);

            if (assignedUser != null && assignedUser.UserId != userId)
                return ServiceResult.FailResult("Kuponu kullanmaya yetkiniz bulunmamaktadır!");

            if (assignedUser != null && assignedUser.IsUsed)
                return ServiceResult.FailResult("Kupon daha önce kullanılmış.");

            return ServiceResult.SuccessResult("Kupon kullanıma hazır", coupon);
        }


        public async Task<ServiceResult> ConsumeCouponForCustomer(string couponName, string userId)
        {
            var coupon = await (await genericRepository.GetQueryable())
                .FirstOrDefaultAsync(c => c.Code == couponName);

            if (coupon == null)
                return ServiceResult.FailResult("Kupon bulunamadı!");

            coupon.UsedCount++;

            var userCouponEntity = await (await userCoupon.GetOrderQueryAsync())
                .FirstOrDefaultAsync(uc => uc.CouponId == coupon.Id && uc.UserId == userId && !uc.IsUsed);

            if (userCouponEntity != null)
            {
                userCouponEntity.IsUsed = true;
                userCouponEntity.UsedDate = DateTime.UtcNow.AddHours(3);
            }

            genericRepository.Update(coupon);

            await unitOfWork.SaveChangesAsync();

            return ServiceResult.SuccessResult("Kupon başarıyla kullanıldı.", coupon);
        }


        //Kupon var mı yok mu kontrol etme işlemi
        public async Task<ServiceResult> CheckCouponExists(string couponName)
        {
            if (string.IsNullOrWhiteSpace(couponName))
                return ServiceResult.FailResult("Kupon adı boş olamaz.");

            var coupon = await (await genericRepository.GetQueryable())
                .FirstOrDefaultAsync(c => c.Code == couponName);

            if (coupon == null)
                return ServiceResult.FailResult("Kupon bulunamadı!");

            return ServiceResult.SuccessResult("Kupon bulundu.", coupon);
        }


        // Hem login olmuş kullanıcılar hem de misafir kullanıcılar için kupon tüketme işlemi
        public async Task<ServiceResult> ConsumeCouponAsync(string couponName, string? userId, string? sessionId)
        {
            if (string.IsNullOrWhiteSpace(couponName))
                return ServiceResult.FailResult("Kupon adı boş olamaz.");

            // Kuponu bul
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

            // 🔥 1) LOGIN USER İSE
            if (!string.IsNullOrEmpty(userId))
            {
                var userCouponEntity = await (await userCoupon.GetOrderQueryAsync())
                    .FirstOrDefaultAsync(uc => uc.CouponId == coupon.Id && uc.UserId == userId && !uc.IsUsed);

                if (userCouponEntity != null)
                {
                    userCouponEntity.IsUsed = true;
                    userCouponEntity.UsedDate = DateTime.UtcNow.AddHours(3);
                }

                coupon.UsedCount++;
                genericRepository.Update(coupon);

                await unitOfWork.SaveChangesAsync();

                return ServiceResult.SuccessResult("Kupon kullanıcı için başarıyla tüketildi.", coupon);
            }


            // 🔥 2) MİSAFİR KULLANICI İSE (SESSION ID)
            if (!string.IsNullOrEmpty(sessionId))
            {
                // Her session için kupon 1 kez kullanılabilir (basit yöntem)

                // Session bazlı kupon tüketimi sadece UsedCount artırır
                coupon.UsedCount++;
                genericRepository.Update(coupon);

                await unitOfWork.SaveChangesAsync();

                return ServiceResult.SuccessResult("Kupon misafir kullanıcı için başarıyla tüketildi.", coupon);
            }

            return ServiceResult.FailResult("UserId veya sessionId bulunamadı!");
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
