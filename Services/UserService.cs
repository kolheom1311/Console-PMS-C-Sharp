using System.Collections.Generic;
using ProjectManagementSystem.DataAccess;
using ProjectManagementSystem.Models;

namespace ProjectManagementSystem.Services
{
    public class UserService
    {
        private readonly UserRepository repo = new UserRepository();

        public void Add(User u) => repo.Add(u);
        public List<User> All() => repo.GetAll();
        public void Update(User u) => repo.Update(u);
        public void Delete(int id) => repo.Delete(id);
        public User Login(string email) => repo.GetByEmail(email);
    }
}
