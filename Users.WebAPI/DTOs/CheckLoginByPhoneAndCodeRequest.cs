using Users.Domain.Entities;

namespace Users.WebAPI.DTOs
{
    public class CheckLoginByPhoneAndCodeRequest
    {
        public PhoneNumber PhoneNumber { get; set; }
        public string Code { get; set; }
    }
}
