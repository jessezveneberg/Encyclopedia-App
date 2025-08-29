using EncyclopediaApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EncyclopediaApp.Interfaces
{
    public interface IArticleService
    {
        SearchResult SearchArticles(string searchTerm, int? categoryId, int page = 1, int pageSize = 10);
        Article GetArticleById(int id);
        Task CreateArticleAsync(Article article); // Змінено на асинхронний метод
        Task UpdateArticleAsync(Article article); // Змінено на асинхронний метод
        Task DeleteArticleAsync(int id); // Змінено на асинхронний метод
        IEnumerable<Article> GetArticlesByTag(int tagId);
        Task AddTagToArticleAsync(int articleId, int tagId); // Змінено на асинхронний метод
        Task RemoveTagFromArticleAsync(int articleId, int tagId); // Змінено на асинхронний метод
    }
}