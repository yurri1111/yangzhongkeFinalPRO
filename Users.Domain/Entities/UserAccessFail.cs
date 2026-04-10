namespace Users.Domain.Entities
{
    /// 用户登录失败记录实体，隶属于User聚合
    public record UserAccessFail
    {
        public Guid Id { get; init; }
        public Guid UserId { get; init; }
        public User User { get; init; }
        private bool lockOut; // 是否锁定
        public DateTime? LockoutEnd { get; private set; }
        public int AccessFailedCount { get; private set; }
        private UserAccessFail() { }

        //1.构造函数
        public UserAccessFail(User user)
        {
            Id = Guid.NewGuid();
            User = user;
            UserId = user.Id;
        }

        /// <summary>
        /// 重置登录失败计数
        /// </summary>
        public void Reset()
        {
            lockOut = false;
            LockoutEnd = null;
            AccessFailedCount = 0;
        }

        /// <summary>
        /// 处理一次登录失败
        /// </summary>
        public void Fail()
        {
            AccessFailedCount++;
            if (AccessFailedCount >= 3)
            {
                lockOut = true;
                LockoutEnd = DateTime.Now.AddMinutes(5);
            }
        }

        /// <summary>
        /// 检查用户是否被锁定
        /// </summary>
        public bool IsLockOut()
        {
            if (lockOut)
            {
                if (LockoutEnd >= DateTime.Now)
                    return true;
                // 锁定到期，自动重置
                AccessFailedCount = 0;
                LockoutEnd = null;
                return false;
            }
            return false;
        }
    }
}