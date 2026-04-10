using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Users.Domain.Common;
using Users.Domain.Repositories;
using Users.Domain.Services;
using Users.Infrastructure;
using Users.WebAPI.Filters;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// 注册DbContext
builder.Services.AddDbContext<UserDbContext>(o =>
{
    o.UseSqlServer("Server=.;Database=EF_USER_PRO;Trusted_Connection=True;TrustServerCertificate=True;");
});

// 注册工作单元过滤器
builder.Services.Configure<MvcOptions>(o =>
{
    o.Filters.Add<UnitOfWorkFilter>();
});

// 注册MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// 注册领域服务
builder.Services.AddScoped<UserDomainService>();

// 注册仓储
builder.Services.AddScoped<IUserDomainRepository, UserDomainRepository>();

// 注册短信发送器（Mock）
builder.Services.AddScoped<ISmsCodeSender, MockSmsCodeSender>();


// 注册分布式缓存（开发环境用内存缓存）
builder.Services.AddDistributedMemoryCache();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
