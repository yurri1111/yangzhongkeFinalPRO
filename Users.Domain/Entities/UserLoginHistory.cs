using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Users.Domain.Entities
{
    //登录日志作为聚合根，登录成功 / 失败时，UserLoginHistory 直接生成事件，由 MediatR 异步发布，解耦「登录逻辑」与「日志记录」，符合单一职责原则；
    public record UserLoginHistory : IAggregateRoot
    {
        public long Id { get; init; }
        public Guid? UserId { get; init; }
        public PhoneNumber PhoneNumber { get; init; }
        public DateTime CreatedDateTime { get; init; }
        public string Message { get; init; }
        public PhoneNumber PhoneNumber1 { get; }
        public string Msg { get; }

        private UserLoginHistory() { }

        public UserLoginHistory(Guid? userId, PhoneNumber phoneNumber, string message)
        {
            UserId = userId;
            PhoneNumber = phoneNumber;
            CreatedDateTime = DateTime.Now;
            Message = message;
        }

        public UserLoginHistory(int id, PhoneNumber phoneNumber, string msg)
        {
            Id = id;
            PhoneNumber1 = phoneNumber;
            Msg = msg;
        }
    }
}
