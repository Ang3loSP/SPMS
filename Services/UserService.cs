using SPMS.Models;
using SPMS.Repositories;

namespace SPMS.Services
{
    // FR1: Validates login credentials against the user repository.
    public class UserService
    {
        private readonly IUserRepository _userRepo;

        public UserService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        // Returns the matching User on success, or null on failure.
        // The presentation layer checks for null before proceeding.
        public User ValidateLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            User user = _userRepo.GetByUsername(username);
            if (user == null) return null;

            // Prototype: plain-text comparison.
            // Production upgrade: replace with BCrypt.Verify(password, user.PasswordHash).
            if (user.PasswordHash != password) return null;

            return user;
        }
    }
}
