using Users.Domain.Entities;

namespace Users.WebAPI.DTOs
{
    public class SendLoginByPhoneAndCodeRequest
    {
        public PhoneNumber PhoneNumber { get; set; }
    }
}
