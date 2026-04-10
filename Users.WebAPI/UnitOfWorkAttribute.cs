namespace Users.WebAPI
{

    //自定义特性，用来标记需要变成工作单元的方法
    [AttributeUsage(AttributeTargets.Method)]
    public class UnitOfWorkAttribute : Attribute
    {
        public Type[] DbContextTypes { get; init; }
        public UnitOfWorkAttribute(params Type[] dbContextTypes) 
        {
            DbContextTypes = dbContextTypes;
        }
    }
}
