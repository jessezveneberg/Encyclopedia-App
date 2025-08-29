using EncyclopediaApp.Models;
using System.Collections.Generic;

namespace EncyclopediaApp.ViewModels
{
    public class ArticleIndexViewModel
    {
        public IEnumerable<Article> Articles { get; set; }
        public int TotalItems { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }

        public ArticleIndexViewModel()
        {
            Articles = new List<Article>();
            Page = 1;
            PageSize = 10;
        }
    }
}