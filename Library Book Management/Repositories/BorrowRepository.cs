using Library_Book_Management.Data;
using Library_Book_Management.Models;
using Library_Book_Management.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace Library_Book_Management.Repositories
{
    public class BorrowRepository : IBorrowRepository
    {
        private readonly ApplicationDbContext _db;
        public BorrowRepository(ApplicationDbContext db) => _db = db;

        public async Task BorrowAsync(BorrowRecord record)
        {
            _db.BorrowRecords.Add(record);
            await _db.SaveChangesAsync();
        }

        public async Task ReturnAsync(BorrowRecord record)
        {
            _db.BorrowRecords.Update(record);
            await _db.SaveChangesAsync();
        }

        public async Task<BorrowRecord> GetByIdAsync(int id) =>
            await _db.BorrowRecords.Include(b => b.Book).Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<List<BorrowRecord>> GetByUserAsync(int userId) =>
            await _db.BorrowRecords.Include(b => b.Book).Where(b => b.UserId == userId).ToListAsync();

        public async Task<List<BorrowRecord>> GetActiveBorrowsAsync() =>
            await _db.BorrowRecords.Include(b => b.Book).Include(b => b.User)
                .Where(b => b.ReturnDate == null).ToListAsync();
    }
}
