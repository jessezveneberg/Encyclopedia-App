using EncyclopediaApp.Data;
using EncyclopediaApp.Interfaces;
using EncyclopediaApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace EncyclopediaApp.Repositories
{
    public class ArticleRepository : Repository<Article>, IArticleRepository
    {
        public ArticleRepository(AppDbContext context) : base(context)
        {
        }

        public SearchResult SearchArticles(string searchTerm, int? categoryId, int page = 1, int pageSize = 10)
        {
            IQueryable<Article> query = _context.Articles
                .Include(a => a.Category)
                .Include(a => a.ArticleTags)
                .ThenInclude(at => at.Tag);

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(a => a.Title.Contains(searchTerm) || a.Content.Contains(searchTerm));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(a => a.CategoryId == categoryId.Value);
            }

            var totalItems = query.Count();
            var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return new SearchResult
            {
                Articles = items,
                TotalItems = totalItems,
                Page = page,
                PageSize = pageSize
            };
        }

        public IEnumerable<Article> GetArticlesByTag(int tagId)
        {
            return _context.Articles
                .Include(a => a.Category)
                .Include(a => a.ArticleTags)
                .ThenInclude(at => at.Tag)
                .Where(a => a.ArticleTags.Any(at => at.TagId == tagId))
                .ToList();
        }

        public void AddTagToArticle(int articleId, int tagId)
        {
            var articleTag = new ArticleTag { ArticleId = articleId, TagId = tagId };
            _context.ArticleTags.Add(articleTag);
        }

        public void RemoveTagFromArticle(int articleId, int tagId)
        {
            var articleTag = _context.ArticleTags.Find(articleId, tagId);
            if (articleTag != null)
            {
                _context.ArticleTags.Remove(articleTag);
            }
        }
    }
}