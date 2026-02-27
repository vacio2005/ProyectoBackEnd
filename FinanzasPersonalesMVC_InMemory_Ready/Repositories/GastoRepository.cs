using FinanzasPersonalesMVC.Data;
using FinanzasPersonalesMVC.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace FinanzasPersonalesMVC.Repositories
{
    public class GastoRepository : IGastoRepository
    {
        private readonly ApplicationDbContext _db;

        public GastoRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Gasto>> GetAllAsync()
        {
            return await _db.Gastos
                .AsNoTracking()
                .OrderByDescending(g => g.Fecha)
                .ToListAsync();
        }

        public async Task<Gasto?> GetByIdAsync(int id)
        {
            return await _db.Gastos.FindAsync(id);
        }

        public async Task AddAsync(Gasto gasto)
        {
            await _db.Gastos.AddAsync(gasto);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Gasto gasto)
        {
            _db.Gastos.Update(gasto);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var gasto = await _db.Gastos.FindAsync(id);
            if (gasto == null) return;
            _db.Gastos.Remove(gasto);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _db.Gastos.AnyAsync(g => g.Id == id);
        }
    }
}
