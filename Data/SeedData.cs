using EncyclopediaApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EncyclopediaApp.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<AppDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Створення ролей
            string[] roleNames = { "Адміністратор", "Користувач" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // Створення адміністратора
            var adminEmail = "admin@example.com";
            var adminPassword = "Admin123!";

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Адміністратор");
                }
            }

            // Додавання тестових даних
            await SeedTestData(context);
        }

        private static async Task SeedTestData(AppDbContext context)
        {
            if (!await context.Categories.AnyAsync())
            {
                var categories = new[]
                {
                    new Category { Name = "Наука" },
                    new Category { Name = "Технології" },
                    new Category { Name = "Мистецтво" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }

            if (!await context.Tags.AnyAsync())
            {
                var tags = new[]
                {
                    new Tag { Name = "Історія" },
                    new Tag { Name = "Фізика" },
                    new Tag { Name = "Програмування" }
                };

                await context.Tags.AddRangeAsync(tags);
                await context.SaveChangesAsync();
            }

            if (!await context.Articles.AnyAsync())
            {
                var categories = await context.Categories.ToListAsync();
                var tags = await context.Tags.ToListAsync();

                var articles = new[]
                {
                    new Article
                    {
                        Title = "Вступ до фізики",
                        Content = "Фізика - це наука про природу...",
                        CategoryId = categories[0].Id,
                        CreatedAt = DateTime.Now,
                        ArticleTags = new List<ArticleTag>
                        {
                            new ArticleTag { TagId = tags[1].Id }
                        }
                    },
                    new Article
                    {
                        Title = "Основи програмування",
                        Content = "Програмування - це процес створення програм...",
                        CategoryId = categories[1].Id,
                        CreatedAt = DateTime.Now,
                        ArticleTags = new List<ArticleTag>
                        {
                            new ArticleTag { TagId = tags[2].Id }
                        }
                    }
                };

                await context.Articles.AddRangeAsync(articles);
                await context.SaveChangesAsync();
            }
        }
    }
}