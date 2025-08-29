using EncyclopediaApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EncyclopediaApp.Interfaces
{
    public interface IBookmarkRepository : IRepository<Bookmark>
    {
        Task<IEnumerable<Bookmark>> GetUserBookmarksAsync(string userId);
        Task AddBookmarkAsync(string userId, int articleId); // Змінено сигнатуру
        Task RemoveBookmarkAsync(int bookmarkId);
        Task<bool> IsArticleBookmarkedAsync(string userId, int articleId);
        Task<Bookmark> GetBookmarkAsync(string userId, int articleId);
    }
}