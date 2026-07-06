namespace SPMS.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }

        public User(int userId, string username, string passwordHash, UserRole role)
        {
            UserId = userId;
            Username = username;
            PasswordHash = passwordHash;
            Role = role;
        }
    }
}
