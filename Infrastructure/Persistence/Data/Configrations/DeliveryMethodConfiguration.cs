using DomainLayer.Models.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configrations
{
    public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {

            builder.ToTable("DeliveryMethods");
           
            builder.Property(d => d.ShortName)
                .HasColumnType("varchar")
                   .IsRequired()
                   .HasMaxLength(50);
            builder.Property(d => d.Description)
                .HasColumnType("varchar")
                   .IsRequired()
                   .HasMaxLength(250);
            builder.Property(d => d.Price)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();
            builder.Property(d => d.DeliveryTime)
                .HasColumnType("varchar")
                   .IsRequired()
                   .HasMaxLength(100);


        }
    }
}
