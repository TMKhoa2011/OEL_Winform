using OEL_PMUD.DTO;

namespace OEL_PMUD
{
    public static class Session
    {
        // Lưu trữ thông tin người dùng đang đăng nhập hiện tại
        public static UserDTO? CurrentUser { get; set; }
    }
}
