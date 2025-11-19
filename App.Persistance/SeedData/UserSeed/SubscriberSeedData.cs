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
                        FullName = "Doğan Yıldırım",
                        Number = "539 359 75 36",
                        IsActive = true
                    }
                );
        }
    }
}