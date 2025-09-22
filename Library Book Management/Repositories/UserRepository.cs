using Library_Book_Management.Data;
using Library_Book_Management.Models;
using Library_Book_Management.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Library_Book_Management.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _db;
        public UserRepository(ApplicationDbContext db) => _db = db;

        public async Task<List<User>> GetAllAsync() => await _db.Users.AsNoTracking().ToListAsync();
        public async Task<User> GetByIdAsync(int id) => await _db.Users.FindAsync(id);
        public async Task AddAsync(User user) { _db.Users.Add(user); await _db.SaveChangesAsync(); }
    }
}
