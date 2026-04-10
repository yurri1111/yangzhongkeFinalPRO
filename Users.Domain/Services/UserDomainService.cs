using Users.Domain.Common;
using Users.Domain.Entities;
using Users.Domain.Repositories;

namespace Users.Domain.Services
{
    /// 用户领域服务，处理跨聚合的业务逻辑
    public class UserDomainService
    {
        private readonly IUserDomainRepository _repository;
        private readonly ISmsCodeSender _smsSender;

        public UserDomainService(IUserDomainRepository repository, ISmsCodeSender smsSender)
        {
            _repository = repository;
            _smsSender = smsSender;
        }

        //用户登录系统需要实现以下功能
        #region 密码登录逻辑
        public async Task<UserAccessResult> CheckLoginAsync(PhoneNumber phoneNum, string password)
        {
            User user = await _repository.FindOneAsync(phoneNum);
            UserAccessResult result;
            
            if (user == null)
                result = UserAccessResult.PhoneNumberNotFound;
            else if (IsLockOut(user))
                result = UserAccessResult.Lockout;
            else if (!user.HasPassword())
                result = UserAccessResult.NoPassword;
            else if (user.CheckPassword(password))
                result = UserAccessResult.OK;
            else
                result = UserAccessResult.PasswordError;

            return result;
        }
        #endregion

        #region 验证码登录逻辑
        public async Task<CheckCodeResult> CheckCodeAsync(PhoneNumber phoneNum, string code)
        {
            var user = await _repository.FindOneAsync(phoneNum);
            if (user == null)
                return CheckCodeResult.PhoneNumberNotFound;

            if (IsLockOut(user))
                return CheckCodeResult.Lockout;

            string? codeInServer = await _repository.RetrievePhoneCodeAsync(phoneNum);
            if (string.IsNullOrEmpty(codeInServer))
                return CheckCodeResult.CodeError;

            if (code == codeInServer)
            {
                // 验证码正确，重置失败计数
                ResetAccessFail(user);
                return CheckCodeResult.OK;
            }
            else
            {
                // 验证码错误，记录失败
                AccessFail(user);
                return CheckCodeResult.CodeError;
            }
        }

        /// <summary>
        /// 发送登录验证码
        /// </summary>
        public async Task SendCodeAsync(PhoneNumber phoneNum)
        {
            // 生成6位随机验证码
            var code = new Random().Next(100000, 999999).ToString();
            // 保存验证码到缓存
            await _repository.SavePhoneCodeAsync(phoneNum, code);
            // 发送短信
            await _smsSender.SendCodeAsync(phoneNum, code);
        }
        #endregion



        //以下是辅助方法
        // 检查用户是否被锁定
        public static bool IsLockOut(User user)
        {
            if (user.AccessFail == null)
            {
                user.AccessFail = new UserAccessFail(user);
                return false;
            }
            return user.AccessFail.IsLockOut();
        }

        // 登录失败一次
        public static void AccessFail(User user)
        {
            if (user.AccessFail == null)
            {
                user.AccessFail = new UserAccessFail(user);
            }
            user.AccessFail.Fail();
        }

        // 重置失败次数
        public static void ResetAccessFail(User user)
        {
            if (user.AccessFail == null)
            {
                user.AccessFail = new UserAccessFail(user);
            }
            user.AccessFail.Reset();
        }
    }
}
