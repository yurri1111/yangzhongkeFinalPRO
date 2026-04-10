using Microsoft.AspNetCore.Mvc;
using Users.Domain.Entities;
using Users.Domain.Repositories;
using Users.Infrastructure;
using Users.WebAPI.DTOs;

namespace Users.WebAPI.Controllers
{

    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CRUDController : Controller
    {
        private readonly IUserDomainRepository _userRepository;
        private readonly UserDbContext _userDbContext;

        public CRUDController(IUserDomainRepository userRepository, UserDbContext userDbContext)
        {
            _userRepository = userRepository;
            _userDbContext = userDbContext;
        }

        /// <summary>
        /// 新增用户
        /// </summary>
        [HttpPost]
        [UnitOfWork(typeof(UserDbContext))]
        public async Task<IActionResult> AddNewUser(AddUserRequest req)
        {
            if (await _userRepository.FindOneAsync(req.phoneNo) != null)
                return BadRequest("手机号已经存在");

            var user = new User(req.phoneNo);
            user.ChangePassword(req.password);
            _userDbContext.Users.Add(user);

            return Ok("完成");
        }
    }
}
