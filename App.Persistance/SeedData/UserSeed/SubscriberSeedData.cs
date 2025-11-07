using App.Core.Entities.UserManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.UserSeed
{
    public class SubscriberSeedData : IEntityTypeConfiguration<Subscriber>
    {
        public void Configure(EntityTypeBuilder<Subscriber> builder)
        {
            builder.HasData
                (
                    new Subscriber
                    {
                        Id = 1,
                        Email = "dgnyldrmcoc@gmail.com",
                        IsActive = true
                    }
                );
        }
    }
}