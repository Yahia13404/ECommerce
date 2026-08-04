using E_commerce.domain.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Infrastructure.Data.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.SubTotal)
                .HasColumnType("decimal(10,2)");

            builder.Property(o => o.BuyerEmail)
                .IsRequired()
               .HasMaxLength(250);

            builder.Property(o => o.Status)
               .HasConversion<string>().HasMaxLength(50);


            builder.OwnsOne(o => o.ShippingAddress); 

        }
    }
}
