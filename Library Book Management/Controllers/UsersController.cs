using Library_Book_Management.Models;
using Library_Book_Management.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Library_Book_Management.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserService _userService;
        private readonly IBorrowService _borrowService;

        public UsersController(IUserService userService, IBorrowService borrowService)
        {
            _userService = userService;
            _borrowService = borrowService;
        }

        // GET: List all users
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
            return View(users);
        }

        // GET: Add new user
        public IActionResult Create() => View();

        // POST: Add new user
        [HttpPost]
        public async Task<IActionResult> Create(User model)
        {
            if (!ModelState.IsValid) return View(model);
            await _userService.AddAsync(model);
            return RedirectToAction(nameof(Index));
        }

        // GET: View borrowed books for a specific user
        public async Task<IActionResult> BorrowedBooks(int id)
        {
            var list = await _borrowService.GetBorrowedByUserAsync(id);
            ViewBag.UserId = id;
            return View(list);
        }
    }
}
