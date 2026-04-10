using Users.Domain.Entities;

namespace Users.Domain.Common
{
    /// 短信发送防腐层接口，隔离外部短信服务
    public interface ISmsCodeSender
    {
        Task SendCodeAsync(PhoneNumber phoneNumber, string code);
    }
}
