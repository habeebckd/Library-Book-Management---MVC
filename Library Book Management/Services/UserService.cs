using Library_Book_Management.Models;
using Library_Book_Management.Repositories.Interfaces;
using Library_Book_Management.Services.Interfaces;

namespace Library_Book_Management.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo) => _repo = repo;

        public Task AddAsync(User user) => _repo.AddAsync(user);
        public Task<List<User>> GetAllAsync() => _repo.GetAllAsync();
        public Task<User> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
    }
}
