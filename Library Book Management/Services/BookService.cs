using Library_Book_Management.Models;
using Library_Book_Management.Repositories.Interfaces;
using Library_Book_Management.Services.Interfaces;

namespace Library_Book_Management.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;
        public BookService(IBookRepository repo) => _repo = repo;

        public Task AddAsync(Book book) => _repo.AddAsync(book);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
        public Task<List<Book>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Book> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<List<Book>> GetAvailableAsync() => _repo.GetAvailableAsync();
        public Task UpdateAsync(Book book) => _repo.UpdateAsync(book);
    }
}
