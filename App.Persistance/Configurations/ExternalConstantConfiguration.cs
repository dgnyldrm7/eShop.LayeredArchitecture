using App.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations
{
    public class ExternalConstantConfiguration : IEntityTypeConfiguration<ExternalConstant>
    {
        public void Configure(EntityTypeBuilder<ExternalConstant> builder)
        {
            builder.ToTable("ExternalConstants");

            builder.HasKey(x => x.Id);
        }
    }
}
