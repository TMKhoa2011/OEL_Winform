using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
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

        public User? Login(string account, string password)
        {
            if (string.IsNullOrWhiteSpace(account) || string.IsNullOrWhiteSpace(password))
                return null;

            return _userRepository.Authenticate(account, password);
        }

        public bool ResetPassword(string email, string phone, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(newPassword))
                return false;

            return _userRepository.ResetPassword(email, phone, newPassword);
        }

        public List<UserDTO> GetUsers()
        {
            return _userRepository.GetAllUsers();
        }

        public string CreateUser(string fullname, string email, string password, string role, string phone = "")
        {
            return _userRepository.AddUser(
                fullname.Trim(),
                email.Trim(),
                password,
                string.IsNullOrWhiteSpace(role) ? "Student" : role.Trim(),
                phone.Trim()
            );
        }

        public void UpdateUser(string userId, string fullname, string email, string role, string phone = "", string? newPassword = null)
        {
            _userRepository.UpdateUser(
                userId,
                fullname.Trim(),
                email.Trim(),
                string.IsNullOrWhiteSpace(role) ? "Student" : role.Trim(),
                phone.Trim(),
                newPassword
            );
        }

        public void DeleteUser(string userId)
        {
            _userRepository.DeleteUser(userId);
        }
    }
}
