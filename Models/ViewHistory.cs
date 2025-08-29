using System;

namespace EncyclopediaApp.Models
{
    public class ViewHistory
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int ArticleId { get; set; }
        public Article Article { get; set; }
        public DateTime ViewedAt { get; set; } = DateTime.Now;
    }
}