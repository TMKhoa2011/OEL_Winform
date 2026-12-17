using System;

namespace OEL_PMUD.DTO
{
    public class UserDTO
    {
        public string Id { get; set; } = string.Empty;
        public string? Fullname { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Passwordhash { get; set; }
        public string? Role { get; set; }
        public DateTime Createdat { get; set; }
    }
}
