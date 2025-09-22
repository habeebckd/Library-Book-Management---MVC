using Library_Book_Management.Models;

namespace Library_Book_Management.Repositories.Interfaces
{
    public interface IBorrowRepository
    {
        Task BorrowAsync(BorrowRecord record);
        Task ReturnAsync(BorrowRecord record);
        Task<BorrowRecord> GetByIdAsync(int id);
        Task<List<BorrowRecord>> GetByUserAsync(int userId);
        Task<List<BorrowRecord>> GetActiveBorrowsAsync(); // not returned yet
    }
}
