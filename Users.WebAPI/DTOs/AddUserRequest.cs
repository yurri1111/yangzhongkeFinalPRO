using Users.Domain.Entities;

namespace Users.WebAPI.DTOs
{

    public class AddUserRequest
    {
        [System.Text.Json.Serialization.JsonInclude]
        public PhoneNumber phoneNo { get; set; }
        [System.Text.Json.Serialization.JsonInclude]
        public string password { get; set; }
    }
}
