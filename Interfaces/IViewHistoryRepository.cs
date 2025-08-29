using EncyclopediaApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EncyclopediaApp.Interfaces
{
    public interface IViewHistoryRepository : IRepository<ViewHistory>
    {
        Task<IEnumerable<ViewHistory>> GetUserHistoryAsync(string userId); // Додаємо асинхронний метод
    }
}