using EncyclopediaApp.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EncyclopediaApp.ViewModels
{
    public class ArticleEditViewModel
    {
        public Article Article { get; set; } = new Article(); // Ініціалізація Article
        public IEnumerable<Category> Categories { get; set; } = new List<Category>(); // Ініціалізація Categories
        public IEnumerable<Tag> AllTags { get; set; } = new List<Tag>(); // Ініціалізація AllTags
        public List<int> SelectedTagIds { get; set; } = new List<int>(); // Ініціалізація SelectedTagIds
    }
}