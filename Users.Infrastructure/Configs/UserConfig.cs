using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Domain.Entities;

namespace Users.Infrastructure.Configs
{
    internal class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<User> builder)
        {
            builder.ToTable("users");
            builder.OwnsOne(x => x.PhoneNumber, nb =>
            {
                nb.Property(x => x.RegionCode).HasMaxLength(5).IsUnicode(false);
                nb.Property(x => x.Number).HasMaxLength(20).IsUnicode(false);
            });
            // 私有字段映射
            builder.Property("passwordHash").HasMaxLength(100).IsUnicode(false);
            // 一对一关联：User与UserAccessFail
            builder.HasOne(x => x.AccessFail)
                .WithOne(x => x.User)
                .HasForeignKey<UserAccessFail>(x => x.UserId);
        }
    }
}
