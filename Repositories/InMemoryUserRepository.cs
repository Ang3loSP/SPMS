using System;
using System.Collections.Generic;
using SPMS.Models;

namespace SPMS.Repositories
{
    // Seeded with two users at startup.
    // Passwords stored as plain-text for prototype readability;
    // a BCrypt upgrade is documented in the Phase 5 Feature Addition Report.
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users;

        public InMemoryUserRepository()
        {
            _users = new List<User>
            {
                new User(1, "angelo",  "pass123",  UserRole.RegisteredUser),
                new User(2, "admin",   "admin123", UserRole.Administrator)
            };
        }

        public User GetByUsername(string username)
        {
            foreach (User u in _users)
            {
                if (string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase))
                    return u;
            }
            return null;
        }

        public User GetById(int userId)
        {
            foreach (User u in _users)
            {
                if (u.UserId == userId) return u;
            }
            return null;
        }

        public List<User> GetAll() { return _users; }
    }
}
