using Library_Book_Management.Models;
using Library_Book_Management.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library_Book_Management.Controllers
{
    public class BorrowController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IUserService _userService;
        private readonly IBorrowService _borrowService;

        public BorrowController(IBookService bookService, IUserService userService, IBorrowService borrowService)
        {
            _bookService = bookService;
            _userService = userService;
            _borrowService = borrowService;
        }

        // GET: Borrow a book
        public async Task<IActionResult> Borrow()
        {
            var books = await _bookService.GetAvailableAsync();
            var users = await _userService.GetAllAsync();

            ViewBag.Books = new SelectList(books, "Id", "Title");
            ViewBag.Users = new SelectList(users, "Id", "UserName");

            return View(new BorrowRecord()); // ✅ pass empty model
        }

        // POST: Borrow a book
        [HttpPost]
        public async Task<IActionResult> Borrow(BorrowRecord model)
        {
            if (!ModelState.IsValid)
            {
                var books = await _bookService.GetAvailableAsync();
                var users = await _userService.GetAllAsync();
                ViewBag.Books = new SelectList(books, "Id", "Title");
                ViewBag.Users = new SelectList(users, "Id", "UserName");

                return View(model);
            }

            var result = await _borrowService.BorrowBookAsync(model.BookId, model.UserId);
            TempData[result.success ? "Success" : "Error"] = result.message;

            return RedirectToAction(nameof(Borrow));
        }

        // POST: Return a book
        [HttpPost]
        public async Task<IActionResult> Return(int borrowRecordId)
        {
            var result = await _borrowService.ReturnBookAsync(borrowRecordId);
            TempData[result.success ? "Success" : "Error"] = result.message;
            return RedirectToAction(nameof(ActiveBorrows));
        }

        // GET: List of currently borrowed books
        public async Task<IActionResult> ActiveBorrows()
        {
            var active = await _borrowService.GetActiveBorrowsAsync();
            return View(active);
        }


    }
}
