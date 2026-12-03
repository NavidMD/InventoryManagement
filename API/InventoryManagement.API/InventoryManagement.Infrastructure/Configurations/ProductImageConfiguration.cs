using InventoryManagement.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Infrastructure.Configurations
{
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.ToTable("ProductImages");
            builder.HasKey(x => x.Id);

            //Properties
            builder.Property(x => x.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property<int>(x => x.DisplayOrder)
                .IsRequired()
                .HasDefaultValue(1);
            builder.Property(x => x.IsPrimary)
                .IsRequired()
                .HasDefaultValue(false);

            //Unique Properties
            builder.HasIndex(x => x.ProductId)
                .IsUnique()
                .HasFilter("[IsPrimary] = 1");

            //Relations
            builder.HasOne(p => p.Product)
                .WithMany(p => p.Images)
                .HasForeignKey(p => p.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
