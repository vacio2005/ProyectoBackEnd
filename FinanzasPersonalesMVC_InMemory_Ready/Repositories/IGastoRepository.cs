using FinanzasPersonalesMVC.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanzasPersonalesMVC.Repositories
{
    public interface IGastoRepository
    {
        Task<IEnumerable<Gasto>> GetAllAsync();
        Task<Gasto?> GetByIdAsync(int id);
        Task AddAsync(Gasto gasto);
        Task UpdateAsync(Gasto gasto);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
