using App.Core.Entities.PromotionManagment;

namespace App.Core.Interfaces.Services.PromotionManagement
{
    public interface IUserCoupon
    {
        Task<IQueryable<UserCoupon>> GetOrderQueryAsync();
    }
}
