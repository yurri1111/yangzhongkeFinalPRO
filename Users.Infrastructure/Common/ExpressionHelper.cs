using System.Linq.Expressions;
using Users.Domain.Entities;

namespace Users.Infrastructure;

public static class ExpressionHelper
{
    /// <summary>
    /// 专门为 PhoneNumber 值对象生成 EF Core 可识别的相等表达式
    /// 直接拆解为 RegionCode 和 Number 两个字段的 AND 条件
    /// </summary>
    public static Expression<Func<User, bool>> MakePhoneNumberEqual(PhoneNumber phoneNumber)
    {
        // 1. 构建参数表达式：u =>
        var parameter = Expression.Parameter(typeof(User), "u");

        // 2. 访问 u.PhoneNumber.RegionCode
        var phoneNumProp = Expression.Property(parameter, nameof(User.PhoneNumber));
        var regionCodeProp = Expression.Property(phoneNumProp, nameof(PhoneNumber.RegionCode));
        var regionCodeConstant = Expression.Constant(phoneNumber.RegionCode, typeof(string));
        var regionCodeEqual = Expression.Equal(regionCodeProp, regionCodeConstant);

        // 3. 访问 u.PhoneNumber.Number
        var numberProp = Expression.Property(phoneNumProp, nameof(PhoneNumber.Number));
        var numberConstant = Expression.Constant(phoneNumber.Number, typeof(string));
        var numberEqual = Expression.Equal(numberProp, numberConstant);

        // 4. 组合两个条件：RegionCode == xxx AND Number == xxx
        var andAlso = Expression.AndAlso(regionCodeEqual, numberEqual);

        // 5. 生成最终表达式：u => u.PhoneNumber.RegionCode == "xxx" && u.PhoneNumber.Number == "xxx"
        return Expression.Lambda<Func<User, bool>>(andAlso, parameter);
    }
}