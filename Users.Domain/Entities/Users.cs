using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Domain.Common;

namespace Users.Domain.Entities
{

    /// 用户聚合根，封装用户核心业务逻辑
    public record User : IAggregateRoot
    {
        public Guid Id { get; init; }
        public PhoneNumber PhoneNumber { get; private set; }
        private string? passwordHash; // 密码哈希值（私有，仅通过方法修改）
        public UserAccessFail AccessFail { get;  set; }
        private User() { }

        //1.创建新用户
        public User(PhoneNumber phoneNumber)
        {
            Id = Guid.NewGuid();
            PhoneNumber = phoneNumber;
            AccessFail = new UserAccessFail(this);
        }

        /// <summary>
        /// 是否设置了密码
        /// </summary>
        public bool HasPassword() => !string.IsNullOrEmpty(passwordHash);

        /// <summary>
        /// 修改密码
        /// </summary>
        public void ChangePassword(string value)
        {
            if (value.Length <= 3)
                throw new ArgumentException("密码长度不能小于3");
            passwordHash = HashHelper.ComputeMd5Hash(value);
        }

        /// <summary>
        /// 校验密码是否正确
        /// </summary>
        public bool CheckPassword(string password)
        {
            return passwordHash == HashHelper.ComputeMd5Hash(password);
        }

        /// <summary>
        /// 修改手机号
        /// </summary>
        public void ChangePhoneNumber(PhoneNumber phoneNumbers)
        {
            PhoneNumber = phoneNumbers;
        }
    }
}
