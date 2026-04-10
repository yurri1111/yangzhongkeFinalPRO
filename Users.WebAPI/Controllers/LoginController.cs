using Microsoft.AspNetCore.Mvc;
using Users.Domain.Common;
using Users.Domain.Services;
using Users.WebAPI.DTOs;

namespace Users.WebAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LoginController : Controller
    {
        private readonly UserDomainService _domainService;
        public LoginController(UserDomainService domainService)
        {
            _domainService = domainService;
        }

        /// <summary>
        /// 手机号+密码登录
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> LoginByPhoneAndPwd(LoginByPhoneAndPwdRequest req)
        {
            if (req.Password.Length < 3)
                return BadRequest("密码的长度不能小于3");

            var phoneNum = req.PhoneNumber;
            var result = await _domainService.CheckLoginAsync(phoneNum, req.Password);

            return result switch
            {
                UserAccessResult.OK => Ok("登录成功"),
                UserAccessResult.PhoneNumberNotFound => BadRequest("手机号或者密码错误"),
                UserAccessResult.Lockout => BadRequest("用户被锁定，请稍后再试"),
                UserAccessResult.NoPassword => BadRequest("手机号或者密码错误"),
                UserAccessResult.PasswordError => BadRequest("手机号或者密码错误"),
                _ => throw new NotImplementedException()
            };
        }

        /// <summary>
        /// 发送登录验证码
        /// </summary>
        [HttpPost]
        [UnitOfWork]
        public async Task<IActionResult> SendLoginCode(SendLoginByPhoneAndCodeRequest req)
        {
            await _domainService.SendCodeAsync(req.PhoneNumber);
            return Ok("验证码已发送");
        }

        /// <summary>
        /// 手机号+验证码登录
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> LoginByPhoneAndCode(CheckLoginByPhoneAndCodeRequest req)
        {
            var result = await _domainService.CheckCodeAsync(req.PhoneNumber, req.Code);
            return result switch
            {
                CheckCodeResult.OK => Ok("登录成功"),
                CheckCodeResult.PhoneNumberNotFound => BadRequest("手机号或者验证码错误"),
                CheckCodeResult.Lockout => BadRequest("用户被锁定，请稍后再试"),
                CheckCodeResult.CodeError => BadRequest("手机号或者验证码错误"),
                _ => throw new NotImplementedException()
            };
        }

    }
}
