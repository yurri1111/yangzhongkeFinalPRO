using MediatR;
using Users.Domain.Events;
using Users.Domain.Repositories;
using Users.Infrastructure;

namespace Users.WebAPI
{

    /// 用户登录结果事件处理器，异步记录登录日志
    public class UserAccessResultEventHandler : INotificationHandler<UserAccessResultEvent>
    {
        private readonly IUserDomainRepository _userRepository;
        private readonly UserDbContext _userDbCtx;

        public UserAccessResultEventHandler(IUserDomainRepository userRepository, UserDbContext userDbCtx)
        {
            _userRepository = userRepository;
            _userDbCtx = userDbCtx;
        }
        public async Task Handle(UserAccessResultEvent notification, CancellationToken cancellationToken)
        {
            await _userRepository.AddNewLoginHistoryAsync(notification.PhoneNumber, $"登录结果是{notification.Result}");
            await _userDbCtx.SaveChangesAsync(cancellationToken);
        }
    }
}
