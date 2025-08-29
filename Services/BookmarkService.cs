using EncyclopediaApp.Interfaces;
using EncyclopediaApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EncyclopediaApp.Services
{
    public class BookmarkService : IBookmarkService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookmarkService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Bookmark>> GetUserBookmarksAsync(string userId)
        {
            return await _unitOfWork.Bookmarks.GetUserBookmarksAsync(userId);
        }

        public async Task AddBookmarkAsync(string userId, int articleId)
        {
            await _unitOfWork.Bookmarks.AddBookmarkAsync(userId, articleId);
            await _unitOfWork.CompleteAsync();
        }

        public async Task RemoveBookmarkAsync(int bookmarkId)
        {
            await _unitOfWork.Bookmarks.RemoveBookmarkAsync(bookmarkId);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<bool> IsArticleBookmarkedAsync(string userId, int articleId)
        {
            return await _unitOfWork.Bookmarks.IsArticleBookmarkedAsync(userId, articleId);
        }

        public async Task<Bookmark> GetBookmarkAsync(string userId, int articleId)
        {
            return await _unitOfWork.Bookmarks.GetBookmarkAsync(userId, articleId);
        }
    }
}