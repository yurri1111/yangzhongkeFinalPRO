using MediatR;
using Users.Domain.Common;
using Users.Domain.Entities;

namespace Users.Domain.Events
{
    //用户登录结果的领域事件，用于解耦登录日志记录
    public record UserAccessResultEvent(PhoneNumber PhoneNumber, UserAccessResult Result): INotification;
}
