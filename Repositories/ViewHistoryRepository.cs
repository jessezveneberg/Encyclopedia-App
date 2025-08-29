using EncyclopediaApp.Data;
using EncyclopediaApp.Interfaces;
using EncyclopediaApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EncyclopediaApp.Repositories
{
    public class ViewHistoryRepository : Repository<ViewHistory>, IViewHistoryRepository
    {
        public ViewHistoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ViewHistory>> GetUserHistoryAsync(string userId)
        {
            return await _context.ViewHistories
                .Include(vh => vh.Article)
                .ThenInclude(a => a.Category)
                .Where(vh => vh.UserId == userId)
                .OrderByDescending(vh => vh.ViewedAt)
                .ToListAsync();
        }
    }
}