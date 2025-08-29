using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EncyclopediaApp.Models
{
    public class Article
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Заголовок є обов'язковим")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Вміст є обов'язковим")]
        public string Content { get; set; }
        [Required(ErrorMessage = "Оберіть категорію")]
        public int? CategoryId { get; set; } // Nullable, щоб дозволити ручну перевірку
        public Category Category { get; set; } // Навігаційна властивість, не [Required]
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public MediaType MediaType { get; set; } // Необов’язкове
        public string MediaUrl { get; set; } // Необов’язкове
        public ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();
    }

    public enum MediaType
    {
        None,
        Image,
        Video,
        Audio
    }
}