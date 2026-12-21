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
    public class ReceiptItemConfiguration : IEntityTypeConfiguration<ReceiptItem>
    {
        public void Configure(EntityTypeBuilder<ReceiptItem> builder)
        {
            builder.ToTable("ReceiptItems");
            builder.HasKey(x => x.Id);

            //Properties
            builder.Property(x => x.Quantity)
                .IsRequired();
            builder.Property(x => x.UnitPrice)
                .HasPrecision(18, 0);
            builder.Property(x => x.TotalValue)
                .HasPrecision(18, 0);

            //Relations
            builder.HasOne(x => x.Receipt)
                .WithMany(x => x.ReceiptItems)
                .HasForeignKey(x => x.ReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                //اگر محصول حذف شد مقدار کلید خارجی در سمت وابسته رابطه برابر با نال میشه ولی اطلاعات دیگه باقی میمونه
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
