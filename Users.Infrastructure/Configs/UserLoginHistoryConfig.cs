using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Users.Domain.Entities;

namespace Users.Infrastructure.Configs
{
    internal class UserLoginHistoryConfig : IEntityTypeConfiguration<UserLoginHistory>
    {
        public void Configure(EntityTypeBuilder<UserLoginHistory> builder)
        {
           builder.ToTable("userLoginHistory");
            //因为 PhoneNumber 不是一个独立的业务实体，它没有自己的主键，只是依附于 UserLoginHistory 的「值对象」，EF Core 无法把它当成普通实体映射，必须用 OwnsOne 声明它是「从属对象」
            builder.OwnsOne(x => x.PhoneNumber, nb =>
            {
                nb.Property(b => b.Number).HasMaxLength(20).IsUnicode(false);
                nb.Property(b => b.RegionCode).HasMaxLength(5).IsUnicode(false);
            });
        }
    }
}
