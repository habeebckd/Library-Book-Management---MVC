using Library_Book_Management.Data;
using Library_Book_Management.Models;
using Library_Book_Management.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Library_Book_Management.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly ApplicationDbContext _db;
        public BookRepository(ApplicationDbContext db) => _db = db;

        public async Task<List<Book>> GetAllAsync() => await _db.Books.AsNoTracking().ToListAsync();
        public async Task<Book> GetByIdAsync(int id) => await _db.Books.FindAsync(id);
        public async Task<List<Book>> GetAvailableAsync() =>
            await _db.Books.AsNoTracking().Where(b => b.IsAvailable).ToListAsync();

        public async Task AddAsync(Book book)
        {
            _db.Books.Add(book);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Book book)
        {
            _db.Books.Update(book);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var b = await _db.Books.FindAsync(id);
            if (b != null) { _db.Books.Remove(b); await _db.SaveChangesAsync(); }
        }
    }
}
