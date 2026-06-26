using E_commerce.domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_commerce.Infrastructure.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder) 
        {
            builder.Property(X => X.Name).IsRequired().HasMaxLength(50);
            builder.Property(X => X.PictureUrl).IsRequired().HasMaxLength(200);
            builder.Property(X => X.Description).IsRequired().HasMaxLength(500);
            builder.Property(X => X.Price).HasColumnType("decimal(10,2)") ;
        }
    }
}
