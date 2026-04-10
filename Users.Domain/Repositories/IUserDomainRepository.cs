using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Domain.Entities;
using Users.Domain.Events;

namespace Users.Domain.Repositories
{
    /// 用户领域仓储接口，定义数据访问契约
    public interface IUserDomainRepository
    {
        Task<User?> FindOneAsync(PhoneNumber phoneNumber);
        Task<User?> FindOneAsync(Guid userId);
        Task AddNewLoginHistoryAsync(PhoneNumber phoneNumber, string msg);
        Task PublishEventAsync(UserAccessResultEvent eventData);
        Task SavePhoneCodeAsync(PhoneNumber phoneNumber, string code);
        Task<string?> RetrievePhoneCodeAsync(PhoneNumber phoneNumber);
    }
}
