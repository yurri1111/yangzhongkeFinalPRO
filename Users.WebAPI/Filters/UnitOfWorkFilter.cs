using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection;

namespace Users.WebAPI.Filters
{
    /// 工作单元过滤器，自动提交DbContext的SaveChanges
    public class UnitOfWorkFilter : IAsyncActionFilter
    {

        //context：当前请求的完整上下文（包含 HttpContext、Action 描述、路由信息、依赖注入容器等）
        //next：后续管道的执行委托（代表「执行剩下的过滤器 + 目标 Action 方法」）
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //result：ActionExecutedContext 类型，包含Action 执行后的所有状态：
            //result.Exception：Action 执行中抛出的异常（无异常则为null）
            //result.Result：Action 的返回结果（如OkResult、JsonResult等）
            //其他上下文信息（HttpContext、路由等）
            var result = await next();
            if(result.Exception != null)
            {
                return;
            }

            //actionDesc：当前 Action 的元数据描述，包含 Controller 类型、方法信息、路由、特性等。
            //如果转换失败（null），说明当前请求不是 Controller Action（比如是 Razor Page、Minimal API 等）。
            var actionDesc = context.ActionDescriptor as ControllerActionDescriptor;
            if (actionDesc == null)
            {
                return;
            }

            //uowAttr：Action 方法上标记的UnitOfWorkAttribute实例，包含需要自动提交的DbContextTypes（要提交哪些 DbContext）。
            var uowAttr = actionDesc.MethodInfo.GetCustomAttribute<UnitOfWorkAttribute>();
            if(uowAttr == null) { return; }

            //uowAttr.DbContextTypes：特性中配置的、需要自动提交的DbContext类型集合（比如typeof(AppDbContext)、typeof(OtherDbContext)）。
            foreach (var dbCtxType in uowAttr.DbContextTypes)
            {
                //context.HttpContext.RequestServices.GetService(dbCtxType)：从当前请求的依赖注入容器中，获取对应类型的DbContext实例（ASP.NET Core 默认DbContext是 Scoped 生命周期，和请求绑定）。
                var dbCtx = context.HttpContext.RequestServices.GetService(dbCtxType) as DbContext;
                if (dbCtx != null)
                    await dbCtx.SaveChangesAsync();
            }
        }
    }
}
