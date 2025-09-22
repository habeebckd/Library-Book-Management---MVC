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

        public async Task<IActionResult> Borrow()
        {
            var books = await _bookService.GetAvailableAsync();
            var users = await _userService.GetAllAsync();
            ViewBag.Books = new SelectList(books, "Id", "Title");
            ViewBag.Users = new SelectList(users, "Id", "UserName");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Borrow(int bookId, int userId)
        {
            var result = await _borrowService.BorrowBookAsync(bookId, userId);
            if (!result.success)
            {
                TempData["Error"] = result.message;
            }
            else TempData["Success"] = result.message;
            return RedirectToAction("Borrow");
        }

        [HttpPost]
        public async Task<IActionResult> Return(int borrowRecordId)
        {
            var result = await _borrowService.ReturnBookAsync(borrowRecordId);
            TempData[result.success ? "Success" : "Error"] = result.message;
            return RedirectToAction("ActiveBorrows");
        }

        public async Task<IActionResult> ActiveBorrows()
        {
            var active = await _borrowService.GetActiveBorrowsAsync();
            return View(active);
        }
    }
}
