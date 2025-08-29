using EncyclopediaApp.Interfaces;
using EncyclopediaApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace EncyclopediaApp.Controllers
{
    [Authorize]
    public class BookmarksController : Controller
    {
        private readonly IBookmarkService _bookmarkService;
        private readonly IArticleService _articleService;

        public BookmarksController(
            IBookmarkService bookmarkService,
            IArticleService articleService)
        {
            _bookmarkService = bookmarkService;
            _articleService = articleService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookmarks = await _bookmarkService.GetUserBookmarksAsync(userId);
            return View(bookmarks);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleBookmark(int articleId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isBookmarked = await _bookmarkService.IsArticleBookmarkedAsync(userId, articleId);

            if (isBookmarked)
            {
                var bookmark = await _bookmarkService.GetBookmarkAsync(userId, articleId);
                if (bookmark != null)
                {
                    await _bookmarkService.RemoveBookmarkAsync(bookmark.Id);
                }
            }
            else
            {
                // Оновлено виклик, щоб відповідати сигнатурі AddBookmarkAsync(string userId, int articleId)
                await _bookmarkService.AddBookmarkAsync(userId, articleId);
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { isBookmarked = !isBookmarked });
            }

            return RedirectToAction("Details", "Articles", new { id = articleId });
        }
    }
}