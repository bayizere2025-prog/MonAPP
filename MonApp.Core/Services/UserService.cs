using MonApp.Core.Models;
using System.Collections.Generic;

namespace MonApp.Core.Services
{
    public class UserService
    {
        public List<User> GetAll()
        {
            return new List<User>();
        }

        public User Add(User user)
        {
            return user;
        }

        public bool Delete(int id)
        {
            return true;
        }
    }
}