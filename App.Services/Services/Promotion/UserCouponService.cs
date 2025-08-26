using App.Core.Entities.PromotionManagment;
using App.Core.Interfaces;
using App.Core.Interfaces.Services.PromotionManagement;

namespace App.Services.Services.Promotion
{
    public class UserCouponService : IUserCoupon
    {

        private readonly IGenericRepository<UserCoupon> _userCouponRepository;

        public UserCouponService(IGenericRepository<UserCoupon> userCouponRepository)
        {
            _userCouponRepository = userCouponRepository;
        }

        public Task<IQueryable<UserCoupon>> GetOrderQueryAsync()
        {
            return _userCouponRepository.GetQueryable();
        }
    }
}
