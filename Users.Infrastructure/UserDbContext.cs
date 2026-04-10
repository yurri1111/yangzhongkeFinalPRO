using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Users.Domain.Entities;

namespace Users.Infrastructure
{
    public class UserDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserAccessFail> UserAccessFails { get; set; }
        public DbSet<UserLoginHistory> UserLoginHistories { get; set; }

        public UserDbContext(DbContextOptions<UserDbContext> options):base(options) 
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //EF Core 中自动加载实体配置的经典写法
            //会返回 UserDbContext 这个类所在的程序集（也就是你当前这个类库 / 项目编译后的.dll 文件对应的程序集对象）
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
