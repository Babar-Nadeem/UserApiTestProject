using Microsoft.AspNetCore.Mvc;
using UserMvcApp.Models;
using UserMvcApp.Services;

namespace UserMvcApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUserApiService _userApiService;

        public UsersController(IUserApiService userApiService)
        {
            _userApiService = userApiService;
        }

        // GET: Users
        public async Task<IActionResult> Index(int page = 1, int pageSize = 10)
        {
            var pagedResult = await _userApiService.GetUsersAsync(page, pageSize);
            
            var viewModel = new UserViewModel
            {
                Users = pagedResult.Items,
                TotalCount = pagedResult.TotalCount,
                CurrentPage = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };

            return View(viewModel);
        }

        // GET: Users/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var user = await _userApiService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Users/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user)
        {
            if (ModelState.IsValid)
            {
                var createdUser = await _userApiService.CreateUserAsync(user);
                if (createdUser != null)
                {
                    TempData["SuccessMessage"] = "User created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to create user. Please try again.");
            }

            return View(user);
        }

        // GET: Users/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userApiService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var success = await _userApiService.UpdateUserAsync(id, user);
                if (success)
                {
                    TempData["SuccessMessage"] = "User updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", "Failed to update user. Please try again.");
            }

            return View(user);
        }

        // GET: Users/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userApiService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // POST: Users/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _userApiService.DeleteUserAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "User deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete user. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
