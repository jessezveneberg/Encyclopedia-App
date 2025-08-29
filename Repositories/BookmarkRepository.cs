using EncyclopediaApp.Data;
using EncyclopediaApp.Interfaces;
using EncyclopediaApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace EncyclopediaApp.Repositories
{
    public class BookmarkRepository : Repository<Bookmark>, IBookmarkRepository
    {
        public BookmarkRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Bookmark>> GetUserBookmarksAsync(string userId)
        {
            return await _context.Bookmarks
                .Include(b => b.Article)
                .ThenInclude(a => a.Category)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task AddBookmarkAsync(string userId, int articleId)
        {
            var bookmark = new Bookmark
            {
                UserId = userId,
                ArticleId = articleId,
                CreatedAt = DateTime.Now
            };
            _context.Bookmarks.Add(bookmark);
            // Збереження буде виконано через UnitOfWork у сервісі
        }

        public async Task RemoveBookmarkAsync(int bookmarkId)
        {
            var bookmark = await _context.Bookmarks.FindAsync(bookmarkId);
            if (bookmark != null)
            {
                _context.Bookmarks.Remove(bookmark);
            }
        }

        public async Task<bool> IsArticleBookmarkedAsync(string userId, int articleId)
        {
            return await _context.Bookmarks
                .AnyAsync(b => b.UserId == userId && b.ArticleId == articleId);
        }

        public async Task<Bookmark> GetBookmarkAsync(string userId, int articleId)
        {
            return await _context.Bookmarks
                .FirstOrDefaultAsync(b => b.UserId == userId && b.ArticleId == articleId);
        }
    }
}