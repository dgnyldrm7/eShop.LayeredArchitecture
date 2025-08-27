using App.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.SeedData
{
    public class ExternalConstantSeedData : IEntityTypeConfiguration<ExternalConstant>
    {
        public void Configure(EntityTypeBuilder<ExternalConstant> builder)
        {
            builder.HasData
                (
                    new ExternalConstant
                    {
                        Id = 1,
                        IsActive = true,
                        Location = "upSlider",
                        ContentText = "Yeni Sezon İlk Alışverişinde Sepette %10 İndirim",
                    }
                );
        }
    }
}
