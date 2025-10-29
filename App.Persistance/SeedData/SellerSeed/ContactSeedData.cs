using App.Core.Entities.SellerManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData.SellerSeed
{
    public class ContactSeedData : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.HasData(
                new Contact
                {
                    Id = 1,
                    Name = "Jane Doe",
                    Message = "Hello, I have a question about your products.",
                    Email = "test@mail.com",
                    CreatedAt = new DateTime(2023, 1, 1)
                }
            );
        }
    }
}
