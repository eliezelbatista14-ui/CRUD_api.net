using GestorAlquiler.API.Models;
using GestorAlquiler.API.Repositories;

namespace GestorAlquiler.API.Services
{
    public interface IEquipoService
    {
        Task<IEnumerable<Equipo>> GetAllAsync();
        Task<Equipo> GetByIdAsync(int id);
        Task AddAsync(Equipo equipo);
        Task UpdateAsync(Equipo equipo);
        Task DeleteAsync(int id);
    }

    public class EquipoService : IEquipoService
    {
        private readonly IRepository<Equipo> _repository;

        public EquipoService(IRepository<Equipo> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Equipo>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<Equipo> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);
        public async Task AddAsync(Equipo equipo) => await _repository.AddAsync(equipo);
        public async Task UpdateAsync(Equipo equipo) => await _repository.UpdateAsync(equipo);
        public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);
    }
}
