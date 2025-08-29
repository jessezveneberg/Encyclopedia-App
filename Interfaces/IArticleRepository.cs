using EncyclopediaApp.Models;
using System.Collections.Generic;

namespace EncyclopediaApp.Interfaces
{
    public interface IArticleRepository : IRepository<Article>
    {
        SearchResult SearchArticles(string searchTerm, int? categoryId, int page = 1, int pageSize = 10);
        IEnumerable<Article> GetArticlesByTag(int tagId);
        void AddTagToArticle(int articleId, int tagId);
        void RemoveTagFromArticle(int articleId, int tagId);
    }
}