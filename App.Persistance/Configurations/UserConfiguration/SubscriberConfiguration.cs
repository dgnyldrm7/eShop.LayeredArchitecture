using App.Core.Entities.UserManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistance.Configurations.UserConfiguration
{
    public class SubscriberConfiguration : IEntityTypeConfiguration<Subscriber>
    {
        public void Configure(EntityTypeBuilder<Subscriber> builder)
        {

            builder.ToTable("Subscribers");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.FullName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(s => s.Number)
                .IsRequired();

            builder.Property(s => s.SubscribedOn)
                   .IsRequired();

            builder.Property(s => s.IsActive)
                   .IsRequired();

            builder.HasIndex(x => x.Number)
                .IsUnique();
        }
    }
}