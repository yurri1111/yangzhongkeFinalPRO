using Users.Domain.Entities;

namespace Users.WebAPI.DTOs
{
    public class LoginByPhoneAndPwdRequest
    {
        public PhoneNumber PhoneNumber { get; set; }
        public string Password { get; set; }
    }
}
