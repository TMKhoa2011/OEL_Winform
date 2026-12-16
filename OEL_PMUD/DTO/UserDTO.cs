using System;

namespace OEL_PMUD.DTO
{
    public class UserDTO
    {
        public string Id { get; set; } = string.Empty;
        public string Fullname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime Createdat { get; set; }
    }
}
