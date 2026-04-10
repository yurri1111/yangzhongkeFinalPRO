// MockSmsCodeSender.cs
using System.Diagnostics;
using Users.Domain.Common;
using Users.Domain.Entities;

namespace Users.Infrastructure;

/// <summary>
/// 模拟短信发送器，用于开发测试
/// </summary>
public class MockSmsCodeSender : ISmsCodeSender
{
    public Task SendCodeAsync(PhoneNumber phoneNumber, string code)
    {
        // 实际项目中调用阿里云/腾讯云短信API
        Debug.WriteLine($"向{phoneNumber.Number}发送验证码：{code}");
        return Task.CompletedTask;
    }
}