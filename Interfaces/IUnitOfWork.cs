using EncyclopediaApp.Interfaces;
using EncyclopediaApp.Models;

namespace EncyclopediaApp.Interfaces
{
    public interface IUnitOfWork
    {
        IArticleRepository Articles { get; }
        IRepository<Category> Categories { get; }
        IRepository<Tag> Tags { get; }
        IBookmarkRepository Bookmarks { get; }
        IViewHistoryRepository ViewHistories { get; }
        Task<int> CompleteAsync(); // Асинхронний метод
    }
}

namespace EncyclopediaApp.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IArticleRepository Articles { get; }
        public IRepository<Category> Categories { get; }
        public IRepository<Tag> Tags { get; }
        public IBookmarkRepository Bookmarks { get; }
        public IViewHistoryRepository ViewHistories { get; }

        public UnitOfWork(
            AppDbContext context,
            IArticleRepository articles,
            IRepository<Category> categories,
            IRepository<Tag> tags,
            IBookmarkRepository bookmarks,
            IViewHistoryRepository viewHistories)
        {
            _context = context;
            Articles = articles;
            Categories = categories;
            Tags = tags;
            Bookmarks = bookmarks;
            ViewHistories = viewHistories;
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}