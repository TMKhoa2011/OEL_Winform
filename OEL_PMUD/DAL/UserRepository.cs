using Microsoft.EntityFrameworkCore;
using OEL_PMUD.DTO;
using OEL_PMUD.Models;
using OEL_PMUD.Models.Data;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OEL_PMUD.DAL
{
    public class UserRepository
    {
        public void WarmUp()
        {
            using var db = new Appdbcontext();
            _ = db.Users.AsNoTracking().Any();
        }

        public User? Authenticate(string account, string password)
        {
            using var db = new Appdbcontext();
            OelSampleData.EnsureSeededToDatabase(db);

            string key = account.Trim().ToLower();

            return db.Users
                .AsNoTracking()
                .FirstOrDefault(u =>
                    ((u.Email != null && u.Email.ToLower() == key) ||
                     (u.Phone != null && u.Phone.ToLower() == key)) &&
                    u.Passwordhash == password);
        }

        public bool ResetPassword(string email, string phone, string newPassword)
        {
            using var db = new Appdbcontext();
            string cleanEmail = email.Trim().ToLower();
            string cleanPhone = phone.Trim();

            var user = db.Users.FirstOrDefault(u =>
                u.Email != null && u.Email.ToLower() == cleanEmail &&
                u.Phone == cleanPhone);

            if (user == null) return false;

            user.Passwordhash = newPassword;
            db.SaveChanges();
            return true;
        }

        public List<UserDTO> GetAllUsers()
        {
            using var db = new Appdbcontext();
            return db.Users
                .AsNoTracking()
                .OrderByDescending(u => u.Createdat)
                .ThenBy(u => u.Fullname)
                .Select(u => new UserDTO
                {
                    Id = u.Id,
                    Fullname = u.Fullname ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    Role = u.Role ?? string.Empty,
                    Phone = u.Phone ?? string.Empty,
                    Createdat = u.Createdat
                })
                .ToList();
        }

        public string AddUser(string fullname, string email, string password, string role, string phone)
        {
            using var db = new Appdbcontext();
            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Fullname = fullname,
                Email = email,
                Passwordhash = password,
                Role = role,
                Phone = phone,
                Createdat = DateTime.Now
            };

            db.Users.Add(user);
            db.SaveChanges();
            return user.Id;
        }

        public void UpdateUser(string userId, string fullname, string email, string role, string phone, string? newPassword = null)
        {
            using var db = new Appdbcontext();
            var user = db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return;

            user.Fullname = fullname;
            user.Email = email;
            user.Role = role;
            user.Phone = phone;

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                user.Passwordhash = newPassword;
            }

            db.SaveChanges();
        }

        public void DeleteUser(string userId)
        {
            using var db = new Appdbcontext();
            var user = db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return;

            db.Users.Remove(user);
            db.SaveChanges();
        }
    }
}
