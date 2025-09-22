using Library_Book_Management.Models;
using Library_Book_Management.Repositories.Interfaces;
using Library_Book_Management.Services.Interfaces;

namespace Library_Book_Management.Services
{
    public class BorrowService : IBorrowService
    {
        private readonly IBookRepository _bookRepo;
        private readonly IUserRepository _userRepo;
        private readonly IBorrowRepository _borrowRepo;

        public BorrowService(IBookRepository bookRepo, IUserRepository userRepo, IBorrowRepository borrowRepo)
        {
            _bookRepo = bookRepo;
            _userRepo = userRepo;
            _borrowRepo = borrowRepo;
        }

        public async Task<(bool success, string message)> BorrowBookAsync(int bookId, int userId)
        {
            var book = await _bookRepo.GetByIdAsync(bookId);
            if (book == null) return (false, "Book not found");
            if (!book.IsAvailable) return (false, "Book not available");

            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null) return (false, "User not found");

            // create record and mark book not available
            var record = new BorrowRecord { BookId = bookId, UserId = userId, BorrowDate = DateTime.UtcNow };
            book.IsAvailable = false;

            await _borrowRepo.BorrowAsync(record);
            await _bookRepo.UpdateAsync(book);

            return (true, "Book borrowed successfully");
        }

        public async Task<(bool success, string message)> ReturnBookAsync(int borrowRecordId)
        {
            var record = await _borrowRepo.GetByIdAsync(borrowRecordId);
            if (record == null) return (false, "Borrow record not found");
            if (record.ReturnDate != null) return (false, "Already returned");

            record.ReturnDate = DateTime.UtcNow;
            // mark book as available
            var book = record.Book;
            if (book == null)
            {
                book = await _bookRepo.GetByIdAsync(record.BookId);
            }
            if (book != null)
            {
                book.IsAvailable = true;
                await _bookRepo.UpdateAsync(book);
            }

            await _borrowRepo.ReturnAsync(record);
            return (true, "Book returned successfully");
        }

        public Task<List<BorrowRecord>> GetBorrowedByUserAsync(int userId) => _borrowRepo.GetByUserAsync(userId);
        public Task<List<BorrowRecord>> GetActiveBorrowsAsync() => _borrowRepo.GetActiveBorrowsAsync();
    }
}
