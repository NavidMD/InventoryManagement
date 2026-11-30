using InventoryManagement.Core.Models;
using InventoryManagement.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Infrastructure.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshTokenModel>
    {
        public void Configure(EntityTypeBuilder<RefreshTokenModel> builder)
        {
            builder.ToTable("RefreshTokens");
            builder.HasKey(x => x.Id);

            //Properties
            builder.Property(x => x.RefreshTokenHash)
                .IsRequired()
                .HasMaxLength(44);
            builder.Property(x => x.CreatedAt)
                .IsRequired();
            builder.Property(x => x.RevokedAt);
            builder.Property(x => x.ExpiresAt)
                .IsRequired();

            //Unique Properties
            //رفرش توکن ها یونیک هستند
            //هر یوزر آی دی میتواند چندین رفرش توکن داشته باشد
            //اما هر یوزر آی دی فقط یک رفرش توکن باطل نشده میتواند داشته باشد
            builder.HasIndex(x => x.RefreshTokenHash)
                .IsUnique();
            builder.HasIndex(x => x.UserId)
                .IsUnique()
                .HasFilter("[RevokedAt] IS NULL");

            //Relations
            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
