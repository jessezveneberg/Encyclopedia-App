using EncyclopediaApp.Interfaces;
using EncyclopediaApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EncyclopediaApp.Services
{
    public class ArticleService : IArticleService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ArticleService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public SearchResult SearchArticles(string searchTerm, int? categoryId, int page = 1, int pageSize = 10)
        {
            return _unitOfWork.Articles.SearchArticles(searchTerm, categoryId, page, pageSize);
        }

        public Article GetArticleById(int id)
        {
            // Завантажуємо статтю з пов’язаними даними
            return _unitOfWork.Articles.GetAll(a => a.Id == id, includeProperties: "Category,ArticleTags.Tag")
                .FirstOrDefault();
        }

        public async Task CreateArticleAsync(Article article)
        {
            _unitOfWork.Articles.Add(article);
            await _unitOfWork.CompleteAsync();
        }

        public async Task UpdateArticleAsync(Article article)
        {
            // Завантажуємо існуючу статтю з контексту
            var existingArticle = _unitOfWork.Articles.GetById(article.Id);
            if (existingArticle == null)
            {
                throw new Exception($"Стаття з Id {article.Id} не знайдена.");
            }

            // Оновлюємо поля статті
            existingArticle.Title = article.Title;
            existingArticle.Content = article.Content;
            existingArticle.CategoryId = article.CategoryId;
            existingArticle.MediaUrl = article.MediaUrl;
            existingArticle.MediaType = article.MediaType;
            existingArticle.UpdatedAt = article.UpdatedAt;

            _unitOfWork.Articles.Update(existingArticle);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteArticleAsync(int id)
        {
            _unitOfWork.Articles.Delete(id);
            await _unitOfWork.CompleteAsync();
        }

        public IEnumerable<Article> GetArticlesByTag(int tagId)
        {
            return _unitOfWork.Articles.GetArticlesByTag(tagId);
        }

        public async Task AddTagToArticleAsync(int articleId, int tagId)
        {
            _unitOfWork.Articles.AddTagToArticle(articleId, tagId);
            await _unitOfWork.CompleteAsync();
        }

        public async Task RemoveTagFromArticleAsync(int articleId, int tagId)
        {
            _unitOfWork.Articles.RemoveTagFromArticle(articleId, tagId);
            await _unitOfWork.CompleteAsync();
        }
    }
}