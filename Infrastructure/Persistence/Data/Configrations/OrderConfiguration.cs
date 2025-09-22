using DomainLayer.Models.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Data.Configrations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.Property(o => o.SubTotal)
                .HasColumnType("decimal(18,2)");
            builder.HasMany(o => o.Items)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);
                   
            builder.HasOne(o => o.deliveryMethod)
                .WithMany()
                .HasForeignKey(o => o.DeliveryMethodId);
            builder.OwnsOne(o => o.orderAddress);

        }
    }
}
