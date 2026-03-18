using Microsoft.AspNetCore.Identity;

namespace P7CreateRestApi.Domain
{
    public class User : IdentityUser
    {
        public string Fullname { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}