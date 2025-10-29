using App.Core.Entities.ReturnManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.ReturnReqConfiguration
{
    public class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
    {
        public void Configure(EntityTypeBuilder<ReturnRequest> builder)
        {
            builder.ToTable("ReturnRequests");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Reason)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(x => x.AdminNote)
                   .HasMaxLength(500);

            builder.Property(x => x.Status)
                   .IsRequired();

            builder.HasOne(x => x.OrderItem)
                   .WithOne(oi => oi.ReturnRequest)
                   .HasForeignKey<ReturnRequest>(x => x.OrderItemId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.AppUser)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
