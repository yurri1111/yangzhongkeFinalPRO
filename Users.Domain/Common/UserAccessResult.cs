using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users.Domain.Common
{
    /// 密码登录结果枚举
    public enum UserAccessResult
    {
        OK,
        PhoneNumberNotFound,
        Lockout,
        NoPassword,
        PasswordError
    }
}
