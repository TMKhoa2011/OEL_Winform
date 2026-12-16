using OEL_PMUD.DAL;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using System.Collections.Generic;

namespace OEL_PMUD.BLL
{
    public class UserBLL
    {
        private readonly UserRepository _userRepository = new UserRepository();

        public User? Login(string emailOrName, string password)
        {
            if (string.IsNullOrWhiteSpace(emailOrName) || string.IsNullOrWhiteSpace(password))
                return null;

            return _userRepository.Authenticate(emailOrName, password);
        }

        public bool ResetPassword(string emailOrName, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(emailOrName) || string.IsNullOrWhiteSpace(newPassword))
                return false;

            return _userRepository.ResetPassword(emailOrName, newPassword);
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
