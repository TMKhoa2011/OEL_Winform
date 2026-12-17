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

        public UserDTO? Authenticate(string account, string password)
        {
            using var db = new Appdbcontext();
            string cleanAccount = account.Trim();

            return db.Users
                .AsNoTracking()
                .Where(u =>
                    (u.Email == cleanAccount || u.Phone == cleanAccount || u.Id == cleanAccount) &&
                    u.Passwordhash == password)
                .Select(u => new UserDTO
                {
                    Id = u.Id,
                    Fullname = u.Fullname ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    Phone = u.Phone ?? string.Empty,
                    Passwordhash = u.Passwordhash ?? string.Empty,
                    Role = u.Role ?? string.Empty,
                    Createdat = u.Createdat
                })
                .FirstOrDefault();
        }

        public bool ResetPasswordByEmailAndPhone(string email, string phone, string newPassword)
        {
            using var db = new Appdbcontext();
            string cleanEmail = email.Trim();
            string cleanPhone = phone.Trim();

            var user = db.Users.FirstOrDefault(u => u.Email == cleanEmail && u.Phone == cleanPhone);
            if (user == null) return false;

            user.Passwordhash = newPassword;
            db.SaveChanges();
            return true;
        }

        public List<UserDTO> GetUsers(string? keyword = null)
        {
            using var db = new Appdbcontext();
            var query = db.Users.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLower();
                query = query.Where(u =>
                    (u.Id != null && u.Id.ToLower().Contains(kw)) ||
                    (u.Fullname != null && u.Fullname.ToLower().Contains(kw)) ||
                    (u.Email != null && u.Email.ToLower().Contains(kw)) ||
                    (u.Phone != null && u.Phone.ToLower().Contains(kw)));
            }

            return query
                .OrderBy(u => u.Role)
                .ThenBy(u => u.Id)
                .Select(u => new UserDTO
                {
                    Id = u.Id,
                    Fullname = u.Fullname ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    Phone = u.Phone ?? string.Empty,
                    Passwordhash = u.Passwordhash ?? string.Empty,
                    Role = u.Role ?? string.Empty,
                    Createdat = u.Createdat
                })
                .ToList();
        }

        public UserDTO? GetUserById(string userId)
        {
            using var db = new Appdbcontext();
            return db.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new UserDTO
                {
                    Id = u.Id,
                    Fullname = u.Fullname ?? string.Empty,
                    Email = u.Email ?? string.Empty,
                    Phone = u.Phone ?? string.Empty,
                    Passwordhash = u.Passwordhash ?? string.Empty,
                    Role = u.Role ?? string.Empty,
                    Createdat = u.Createdat
                })
                .FirstOrDefault();
        }

        public bool IsIdOrEmailExists(string id, string email)
        {
            using var db = new Appdbcontext();
            return db.Users.Any(u => u.Id == id || u.Email == email);
        }

        public bool IsEmailUsedByOther(string email, string excludeUserId)
        {
            using var db = new Appdbcontext();
            return db.Users.Any(u => u.Email == email && u.Id != excludeUserId);
        }

        public void AddUser(UserDTO dto)
        {
            using var db = new Appdbcontext();
            var user = new User
            {
                Id = dto.Id,
                Fullname = dto.Fullname ?? string.Empty,
                Email = dto.Email ?? string.Empty,
                Phone = dto.Phone,
                Passwordhash = dto.Passwordhash ?? string.Empty,
                Role = string.IsNullOrWhiteSpace(dto.Role) ? "Student" : dto.Role,
                Createdat = dto.Createdat == default ? DateTime.Now : dto.Createdat
            };

            db.Users.Add(user);
            db.SaveChanges();
        }

        public bool UpdateUser(UserDTO dto)
        {
            using var db = new Appdbcontext();
            var user = db.Users.FirstOrDefault(u => u.Id == dto.Id);
            if (user == null) return false;

            user.Fullname = dto.Fullname ?? string.Empty;
            user.Email = dto.Email ?? string.Empty;
            user.Phone = dto.Phone;
            user.Role = string.IsNullOrWhiteSpace(dto.Role) ? "Student" : dto.Role;

            if (!string.IsNullOrEmpty(dto.Passwordhash))
            {
                user.Passwordhash = dto.Passwordhash;
            }

            db.SaveChanges();
            return true;
        }

        public bool DeleteUser(string userId)
        {
            using var db = new Appdbcontext();
            var user = db.Users.FirstOrDefault(u => u.Id == userId);
            if (user == null) return false;

            db.Users.Remove(user);
            db.SaveChanges();
            return true;
        }
    }
}
