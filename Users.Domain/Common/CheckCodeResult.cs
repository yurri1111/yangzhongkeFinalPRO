using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users.Domain.Common
{
    /// <summary>
    /// 验证码登录结果枚举
    /// </summary>
    public enum CheckCodeResult
    {
        OK,
        PhoneNumberNotFound,
        Lockout,
        CodeError
    }
}
