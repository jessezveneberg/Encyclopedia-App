using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EncyclopediaApp.ViewModels;
using EncyclopediaApp.Models;
using EncyclopediaApp.Interfaces;
using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Identity;

namespace EncyclopediaApp.Controllers
{
    [Authorize]
    public class ArticlesController : Controller
    {
        private readonly IArticleService _articleService;
        private readonly IBookmarkService _bookmarkService;
        private readonly IViewHistoryRepository _viewHistoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ArticlesController> _logger;
        private readonly UserManager<IdentityUser> _userManager;

        public ArticlesController(
            IArticleService articleService,
            IBookmarkService bookmarkService,
            IViewHistoryRepository viewHistoryRepository,
            IUnitOfWork unitOfWork,
            ILogger<ArticlesController> logger,
            UserManager<IdentityUser> userManager)
        {
            _articleService = articleService;
            _bookmarkService = bookmarkService;
            _viewHistoryRepository = viewHistoryRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _userManager = userManager;
        }

        // GET: Articles/Index
        public IActionResult Index(string searchTerm = null, int? categoryId = null, int page = 1, int pageSize = 10)
        {
            // Відображаємо повідомлення про помилку, якщо воно є
            if (TempData["Error"] != null)
            {
                ViewBag.Error = TempData["Error"];
            }

            // Відображаємо повідомлення про успіх, якщо воно є
            if (TempData["Success"] != null)
            {
                ViewBag.Success = TempData["Success"];
            }

            try
            {
                var searchResult = _articleService.SearchArticles(searchTerm, categoryId, page, pageSize);
                var viewModel = new ArticleIndexViewModel
                {
                    Articles = searchResult.Articles,
                    TotalItems = searchResult.TotalItems,
                    Page = searchResult.Page,
                    PageSize = searchResult.PageSize
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка при завантаженні списку статей: {Message}", ex.Message);
                ViewBag.Error = "Виникла помилка при завантаженні списку статей. Спробуйте пізніше.";
                return View(new ArticleIndexViewModel());
            }
        }

        // GET: Articles/Create
        public IActionResult Create()
        {
            var categories = _unitOfWork.Categories.GetAll().ToList();
            var tags = _unitOfWork.Tags.GetAll().ToList();

            var viewModel = new ArticleEditViewModel
            {
                Categories = categories,
                AllTags = tags
            };

            if (!categories.Any())
            {
                _logger.LogWarning("Категорії відсутні у базі даних.");
                ModelState.AddModelError("", "Категорії відсутні. Додайте категорії перед створенням статті.");
            }

            _logger.LogInformation("Завантажено форму створення статті. Категорій: {CategoryCount}, Тегів: {TagCount}",
                viewModel.Categories.Count(), viewModel.AllTags.Count());
            return View(viewModel);
        }

        // POST: Articles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ArticleEditViewModel viewModel)
        {
            _logger.LogInformation("Отримано POST-запит для створення статті. Заголовок: {Title}, Категорія: {CategoryId}, Теги: {TagCount}, MediaType: {MediaType}, MediaUrl: {MediaUrl}",
                viewModel?.Article?.Title, viewModel?.Article?.CategoryId, viewModel?.SelectedTagIds?.Count ?? 0, viewModel?.Article?.MediaType, viewModel?.Article?.MediaUrl);

            if (viewModel == null || viewModel.Article == null)
            {
                _logger.LogError("ViewModel або Article є null");
                ModelState.AddModelError("", "Помилка: дані форми не були отримані коректно.");
            }
            else
            {
                // Ручна перевірка CategoryId
                if (!viewModel.Article.CategoryId.HasValue || viewModel.Article.CategoryId == 0)
                {
                    ModelState.AddModelError("Article.CategoryId", "Оберіть категорію");
                }

                // Видалимо помилки валідації для Category, якщо вони є
                if (ModelState.ContainsKey("Article.Category"))
                {
                    ModelState.Remove("Article.Category");
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        var article = viewModel.Article;
                        article.CreatedAt = DateTime.Now;
                        article.UpdatedAt = DateTime.Now;

                        _logger.LogInformation("Додаємо статтю з Id: {Id}", article.Id);
                        await _articleService.CreateArticleAsync(article);

                        if (viewModel.SelectedTagIds != null && viewModel.SelectedTagIds.Any())
                        {
                            _logger.LogInformation("Додаємо {TagCount} тегів до статті", viewModel.SelectedTagIds.Count);
                            foreach (var tagId in viewModel.SelectedTagIds)
                            {
                                await _articleService.AddTagToArticleAsync(article.Id, tagId);
                            }
                        }

                        _logger.LogInformation("Стаття успішно додана. Id: {Id}", article.Id);
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Помилка при додаванні статті. Внутрішній виняток: {InnerException}", ex.InnerException?.Message);
                        ModelState.AddModelError("", "Виникла помилка при додаванні статті: " + (ex.InnerException?.Message ?? ex.Message));
                    }
                }
                else
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    _logger.LogWarning("Помилки валідації: {Errors}", string.Join(", ", errors));
                    foreach (var error in errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
            }

            viewModel.Categories = _unitOfWork.Categories.GetAll().ToList();
            viewModel.AllTags = _unitOfWork.Tags.GetAll().ToList();
            return View(viewModel);
        }

        // GET: Articles/Edit/{id}
        public IActionResult Edit(int id)
        {
            var article = _articleService.GetArticleById(id);
            if (article == null)
            {
                _logger.LogWarning("Стаття з Id {Id} не знайдена", id);
                return NotFound();
            }

            var categories = _unitOfWork.Categories.GetAll().ToList();
            var tags = _unitOfWork.Tags.GetAll().ToList();

            var viewModel = new ArticleEditViewModel
            {
                Article = article,
                Categories = categories,
                AllTags = tags,
                SelectedTagIds = article.ArticleTags?.Select(at => at.TagId).ToList() ?? new List<int>()
            };

            if (!categories.Any())
            {
                _logger.LogWarning("Категорії відсутні у базі даних.");
                ModelState.AddModelError("", "Категорії відсутні. Додайте категорії перед редагуванням статті.");
            }

            _logger.LogInformation("Завантажено форму редагування статті. Id: {Id}, Категорій: {CategoryCount}, Тегів: {TagCount}",
                id, viewModel.Categories.Count(), viewModel.AllTags.Count());
            return View(viewModel);
        }

        // POST: Articles/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ArticleEditViewModel viewModel)
        {
            _logger.LogInformation("Отримано POST-запит для редагування статті. Id: {Id}, Заголовок: {Title}, Категорія: {CategoryId}, Теги: {TagCount}, MediaType: {MediaType}, MediaUrl: {MediaUrl}",
                viewModel?.Article?.Id, viewModel?.Article?.Title, viewModel?.Article?.CategoryId, viewModel?.SelectedTagIds?.Count ?? 0, viewModel?.Article?.MediaType, viewModel?.Article?.MediaUrl);

            if (viewModel == null || viewModel.Article == null)
            {
                _logger.LogError("ViewModel або Article є null");
                ModelState.AddModelError("", "Помилка: дані форми не були отримані коректно.");
            }
            else
            {
                // Ручна перевірка CategoryId
                if (!viewModel.Article.CategoryId.HasValue || viewModel.Article.CategoryId == 0)
                {
                    ModelState.AddModelError("Article.CategoryId", "Оберіть категорію");
                }

                // Видалимо помилки валідації для Category, якщо вони є
                if (ModelState.ContainsKey("Article.Category"))
                {
                    ModelState.Remove("Article.Category");
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        var article = viewModel.Article;
                        article.UpdatedAt = DateTime.Now;

                        // Оновлюємо статтю
                        _logger.LogInformation("Оновлюємо статтю з Id: {Id}", article.Id);
                        await _articleService.UpdateArticleAsync(article);

                        // Оновлюємо теги
                        // Спочатку видаляємо старі теги
                        _logger.LogInformation("Видаляємо старі теги для статті з Id: {Id}", article.Id);
                        var existingTags = _articleService.GetArticleById(article.Id).ArticleTags.Select(at => at.TagId).ToList();
                        foreach (var tagId in existingTags)
                        {
                            await _articleService.RemoveTagFromArticleAsync(article.Id, tagId);
                        }

                        // Додаємо нові теги
                        if (viewModel.SelectedTagIds != null && viewModel.SelectedTagIds.Any())
                        {
                            _logger.LogInformation("Додаємо {TagCount} нових тегів до статті", viewModel.SelectedTagIds.Count);
                            foreach (var tagId in viewModel.SelectedTagIds)
                            {
                                await _articleService.AddTagToArticleAsync(article.Id, tagId);
                            }
                        }

                        _logger.LogInformation("Стаття успішно відредагована. Id: {Id}", article.Id);
                        return RedirectToAction(nameof(Index));
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Помилка при редагуванні статті. Внутрішній виняток: {InnerException}", ex.InnerException?.Message);
                        ModelState.AddModelError("", "Виникла помилка при редагуванні статті: " + (ex.InnerException?.Message ?? ex.Message));
                    }
                }
                else
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    _logger.LogWarning("Помилки валідації: {Errors}", string.Join(", ", errors));
                    foreach (var error in errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
            }

            viewModel.Categories = _unitOfWork.Categories.GetAll().ToList();
            viewModel.AllTags = _unitOfWork.Tags.GetAll().ToList();
            return View(viewModel);
        }

        // GET: Articles/Delete/{id}
        public IActionResult Delete(int id)
        {
            var article = _articleService.GetArticleById(id);
            if (article == null)
            {
                _logger.LogWarning("Стаття з Id {Id} не знайдена", id);
                return NotFound();
            }

            return View(article);
        }

        // POST: Articles/Delete/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Завантажуємо статтю з пов’язаними тегами
                var article = _articleService.GetArticleById(id);
                if (article == null)
                {
                    _logger.LogWarning("Стаття з Id {Id} не знайдена", id);
                    return NotFound();
                }

                // Видаляємо пов’язані теги
                _logger.LogInformation("Видаляємо теги для статті з Id: {Id}", id);
                var existingTags = article.ArticleTags.Select(at => at.TagId).ToList();
                foreach (var tagId in existingTags)
                {
                    await _articleService.RemoveTagFromArticleAsync(id, tagId);
                }

                // Видаляємо статтю
                _logger.LogInformation("Видаляємо статтю з Id: {Id}", id);
                await _articleService.DeleteArticleAsync(id);

                _logger.LogInformation("Стаття успішно видалена. Id: {Id}", id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка при видаленні статті. Внутрішній виняток: {InnerException}", ex.InnerException?.Message);
                TempData["Error"] = "Виникла помилка при видаленні статті: " + (ex.InnerException?.Message ?? ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Articles/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var article = _articleService.GetArticleById(id);
            if (article == null)
            {
                _logger.LogWarning("Стаття з Id {Id} не знайдена", id);
                return NotFound();
            }

            // Додаємо запис до історії переглядів
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var historyEntry = new ViewHistory
                    {
                        UserId = user.Id,
                        ArticleId = id,
                        ViewedAt = DateTime.Now
                    };
                    _viewHistoryRepository.Add(historyEntry);
                    await _viewHistoryRepository.SaveAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Помилка при додаванні запису до історії переглядів: {Message}", ex.Message);
                // Не перериваємо виконання, просто логуємо помилку
            }

            _logger.LogInformation("Відображено деталі статті. Id: {Id}", id);
            return View(article);
        }
    }
}