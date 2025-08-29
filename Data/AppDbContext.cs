using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using EncyclopediaApp.Models;
using Microsoft.AspNetCore.Identity;

namespace EncyclopediaApp.Data
{
    public class AppDbContext : IdentityDbContext<IdentityUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Article> Articles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ArticleTag> ArticleTags { get; set; }
        public DbSet<Bookmark> Bookmarks { get; set; }
        public DbSet<ViewHistory> ViewHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ArticleTag>()
                .HasKey(at => new { at.ArticleId, at.TagId });

            // Налаштування конвертації MediaType
            modelBuilder.Entity<Article>()
                .Property(a => a.MediaType)
                .HasConversion<string>();

            // Видалено налаштування самозв’язку для Category
        }
    }
}