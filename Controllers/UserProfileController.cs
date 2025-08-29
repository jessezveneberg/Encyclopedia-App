using EncyclopediaApp.Interfaces;
using EncyclopediaApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EncyclopediaApp.Controllers
{
    [Authorize]
    public class UserProfileController : Controller
    {
        private readonly IBookmarkRepository _bookmarkRepository;
        private readonly IViewHistoryRepository _viewHistoryRepository;

        public UserProfileController(
            IBookmarkRepository bookmarkRepository,
            IViewHistoryRepository viewHistoryRepository)
        {
            _bookmarkRepository = bookmarkRepository;
            _viewHistoryRepository = viewHistoryRepository;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var model = new UserProfileViewModel
            {
                Bookmarks = await _bookmarkRepository.GetUserBookmarksAsync(userId),
                ViewHistory = await _viewHistoryRepository.GetUserHistoryAsync(userId)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHistoryEntry(int historyId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var historyEntry = await _viewHistoryRepository.GetByIdAsync(historyId);

            if (historyEntry == null || historyEntry.UserId != userId)
            {
                return NotFound();
            }

            _viewHistoryRepository.Delete(historyId);
            await _viewHistoryRepository.SaveAsync();

            TempData["Success"] = "Запис з історії переглядів успішно видалено!";
            return RedirectToAction(nameof(Index));
        }
    }
}