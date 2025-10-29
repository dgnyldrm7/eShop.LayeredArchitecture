using App.Core.Entities.PromotionManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.PromotionSeed
{
    public class CouponSeedData : IEntityTypeConfiguration<Coupon>
    {
        public void Configure(EntityTypeBuilder<Coupon> builder)
        {
            builder.HasData(
            new Coupon
            {                
                Id = 1,
                SellerId = 1,                
                Code = "COUPON100",
                DiscountAmount = 100,
                UsageLimit = 10,
                UsedCount = 0,
                IsActive = true,
                StartDate = new DateTime(2023, 1, 1),
                EndDate = new DateTime(2023, 1, 1)
            },
            new Coupon
            {
                Id = 2,
                SellerId = 1,
                Code = "dogan50",
                DiscountAmount = 50,
                UsageLimit = 4,
                UsedCount = 0,
                IsActive = true,
                StartDate = new DateTime(2025, 6, 1),
                EndDate = new DateTime(2027, 1, 1)
            },
            new Coupon
            {
                Id = 3,
                SellerId = 1,
                Code = "test20",
                DiscountAmount = 20,
                UsageLimit = 1,
                UsedCount = 0,
                IsActive = true,
                StartDate = new DateTime(2025, 6, 1),
                EndDate = new DateTime(2027, 1, 1)
            }
            );
        }
    }
}