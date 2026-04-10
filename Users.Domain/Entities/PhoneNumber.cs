namespace Users.Domain.Entities;

// 不要用 record！用 class 避免 EF Core 结构相等性解析bug
public class PhoneNumber
{
    // 必须有 public getter，EF Core 才能映射
    public string RegionCode { get; set; }
    public string Number { get; set; }

    // 1. 必须有 public 无参构造（EF Core 实例化用）
    public PhoneNumber() { }

    // 2. 业务用带参构造
    public PhoneNumber(string regionCode, string number)
    {
        RegionCode = regionCode;
        Number = number;
    }

    // 3. 工厂方法（保留校验逻辑）
    public static PhoneNumber Create(string regionCode, string number)
    {
        if (string.IsNullOrWhiteSpace(regionCode))
            throw new ArgumentException("区号不能为空", nameof(regionCode));
        if (string.IsNullOrWhiteSpace(number) || number.Length != 11)
            throw new ArgumentException("手机号格式错误", nameof(number));
        return new PhoneNumber(regionCode, number);
    }

    // 4. 手动实现相等性比较（替代 record 的自动相等，避免 EF Core 误解析）
    public override bool Equals(object? obj)
    {
        if (obj is not PhoneNumber other) return false;
        return RegionCode == other.RegionCode && Number == other.Number;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(RegionCode, Number);
    }

    // 5. 重载 == 运算符
    public static bool operator ==(PhoneNumber? left, PhoneNumber? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(PhoneNumber? left, PhoneNumber? right)
    {
        return !(left == right);
    }
}