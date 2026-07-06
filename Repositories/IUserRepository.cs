using System.Collections.Generic;
using SPMS.Models;

namespace SPMS.Repositories
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        User GetById(int userId);
        List<User> GetAll();
    }
}
