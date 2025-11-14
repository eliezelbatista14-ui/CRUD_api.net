using GestorAlquiler.API.Data;
using GestorAlquiler.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GestorAlquiler.API.Repositories
{
    public class EquipoRepository : IRepository<Equipo>
    {
        private readonly AppDbContext _context;

        public EquipoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Equipo>> GetAllAsync() => await _context.Equipos.ToListAsync();
        public async Task<Equipo> GetByIdAsync(int id) => await _context.Equipos.FindAsync(id);
        public async Task AddAsync(Equipo entity)
        {
            _context.Equipos.Add(entity);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Equipo entity)
        {
            _context.Equipos.Update(entity);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var equipo = await _context.Equipos.FindAsync(id);
            if (equipo != null)
            {
                _context.Equipos.Remove(equipo);
                await _context.SaveChangesAsync();
            }
        }
    }
}
