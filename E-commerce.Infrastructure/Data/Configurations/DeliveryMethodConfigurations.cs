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
    public class DeliveryMethodConfigurations : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.Property(dm => dm.Cost)
                .HasColumnType("decimal(10,2)");

            builder.Property(dm => dm.ShortName)
                .HasColumnType("varchar")
                .HasMaxLength(50);


            builder.Property(dm => dm.Description)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(dm => dm.DeliveryTime)
                .HasColumnType("varchar")
                .HasMaxLength(50);
        }
    }
}
