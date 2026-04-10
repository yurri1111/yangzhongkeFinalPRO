using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Users.Domain.Entities;
using Users.Domain.Events;
using Users.Domain.Repositories;

namespace Users.Infrastructure
{
    public class UserDomainRepository : IUserDomainRepository
    {
        private readonly UserDbContext _dbContext;
        private readonly IDistributedCache _distCache;
        private readonly IMediator _mediator;

        public UserDomainRepository(UserDbContext dbContext, IDistributedCache distCache, IMediator mediator) 
        {
            _dbContext = dbContext;
            _distCache = distCache;
            _mediator = mediator;
        }

        //不包装业务逻辑，只是最单纯的传参查值
        public async Task<User?> FindOneAsync(PhoneNumber phoneNumber)
        {
            // 直接调用专门的 PhoneNumber 相等方法，彻底避免表达式树解析错误
            var user = await _dbContext.Users
                .SingleOrDefaultAsync(ExpressionHelper.MakePhoneNumberEqual(phoneNumber));
            return user;
        }
        public async Task AddNewLoginHistoryAsync(PhoneNumber phoneNumber, string msg)
        {
            var user = FindOneAsync(phoneNumber);
            UserLoginHistory history = new(user.Id,phoneNumber,msg);
            _dbContext.UserLoginHistories.Add(history);
        }

        public async Task<User?> FindOneAsync(Guid userId)
        {
            return await _dbContext.Users.FindAsync(userId);
        }

        #region 验证码登录
        public async Task<string?> RetrievePhoneCodeAsync(PhoneNumber phoneNumber)
        {
            string fullNumber = phoneNumber.RegionCode.ToString() + phoneNumber.Number.ToString();
            string cacheKey = $"LoginByPhoneAndCode_Code_{fullNumber}";
            string? code = await _distCache.GetStringAsync(cacheKey);
            // 验证后删除验证码，防止重复使用
            await _distCache.RemoveAsync(cacheKey);
            return code;
        }

        public async Task SavePhoneCodeAsync(PhoneNumber phoneNumber, string code)
        {
            string fullNumber = phoneNumber.RegionCode + phoneNumber.Number;
            string cacheKey = $"LoginByPhoneAndCode_Code_{fullNumber}";
            // 验证码有效期5分钟
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            };
            await _distCache.SetStringAsync(cacheKey, code, options);
        }
        #endregion

        public Task PublishEventAsync(UserAccessResultEvent eventData)
        {
            return _mediator.Publish(eventData);
        }
    }
}
