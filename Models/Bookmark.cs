using System;

namespace EncyclopediaApp.Models
{
    public class Bookmark
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ArticleId { get; set; }
        public Article Article { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}