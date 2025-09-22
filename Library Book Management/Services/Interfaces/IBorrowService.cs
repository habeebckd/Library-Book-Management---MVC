using Library_Book_Management.Models;

namespace Library_Book_Management.Services.Interfaces
{
    public interface IBorrowService
    {
        Task<(bool success, string message)> BorrowBookAsync(int bookId, int userId);
        Task<(bool success, string message)> ReturnBookAsync(int borrowRecordId);
        Task<List<BorrowRecord>> GetBorrowedByUserAsync(int userId);
        Task<List<BorrowRecord>> GetActiveBorrowsAsync();
    }
}
