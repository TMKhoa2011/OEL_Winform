using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using System;
using System.Collections.Generic;

namespace OEL_PMUD.BLL
{
    public class UserBLL
    {
        private readonly UserRepository _userRepository = new UserRepository();

        public void WarmUpConnection()
        {
            _userRepository.WarmUp();
        }

        public UserDTO? Login(string account, string password)
        {
            if (string.IsNullOrWhiteSpace(account) || string.IsNullOrEmpty(password))
                return null;

            return _userRepository.Authenticate(account.Trim(), password);
        }

        public bool ResetPassword(string email, string phone, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrEmpty(newPassword))
                return false;

            return _userRepository.ResetPasswordByEmailAndPhone(email.Trim(), phone.Trim(), newPassword);
        }

        public List<UserDTO> GetUsers(string? keyword = null)
        {
            return _userRepository.GetUsers(keyword);
        }

        public UserDTO? GetUserById(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId)) return null;
            return _userRepository.GetUserById(userId.Trim());
        }

        public void AddUser(string id, string fullname, string email, string phone, string password, string role)
        {
            string cleanId = id.Trim();
            string cleanName = fullname.Trim();
            string cleanEmail = email.Trim();
            string cleanPhone = phone.Trim();
            string cleanPassword = password.Trim();
            string cleanRole = string.IsNullOrWhiteSpace(role) ? "Student" : role.Trim();

            if (string.IsNullOrEmpty(cleanName) || string.IsNullOrEmpty(cleanEmail) || string.IsNullOrEmpty(cleanPassword))
            {
                throw new ArgumentException("Vui lòng nhập đầy đủ Họ tên, Email và Mật khẩu!");
            }

            if (_userRepository.IsIdOrEmailExists(cleanId, cleanEmail))
            {
                throw new InvalidOperationException("Mã ID hoặc Email đã tồn tại!");
            }

            var dto = new UserDTO
            {
                Id = cleanId,
                Fullname = cleanName,
                Email = cleanEmail,
                Phone = cleanPhone,
                Passwordhash = cleanPassword,
                Role = cleanRole,
                Createdat = DateTime.Now
            };

            _userRepository.AddUser(dto);
        }

        public bool UpdateUser(string id, string fullname, string email, string phone, string password, string role)
        {
            string cleanId = id.Trim();
            string cleanName = fullname.Trim();
            string cleanEmail = email.Trim();
            string cleanPhone = phone.Trim();
            string cleanPassword = password.Trim();
            string cleanRole = string.IsNullOrWhiteSpace(role) ? "Student" : role.Trim();

            if (string.IsNullOrEmpty(cleanName) || string.IsNullOrEmpty(cleanEmail))
            {
                throw new ArgumentException("Họ tên và Email không được để trống!");
            }

            if (_userRepository.IsEmailUsedByOther(cleanEmail, cleanId))
            {
                throw new InvalidOperationException("Email này đã được dùng bởi tài khoản khác!");
            }

            var dto = new UserDTO
            {
                Id = cleanId,
                Fullname = cleanName,
                Email = cleanEmail,
                Phone = cleanPhone,
                Passwordhash = cleanPassword,
                Role = cleanRole
            };

            return _userRepository.UpdateUser(dto);
        }

        public bool DeleteUser(string userId, string? currentLoggedInUserId = null)
        {
            string cleanId = userId.Trim();
            if (string.IsNullOrEmpty(cleanId)) return false;

            if (!string.IsNullOrWhiteSpace(currentLoggedInUserId) &&
                string.Equals(currentLoggedInUserId.Trim(), cleanId, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Không thể xóa tài khoản đang đăng nhập!");
            }

            return _userRepository.DeleteUser(cleanId);
        }
    }
}
