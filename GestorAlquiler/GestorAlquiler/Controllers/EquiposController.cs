using GestorAlquiler.API.Models;
using GestorAlquiler.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestorAlquiler.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquiposController : ControllerBase
    {
        private readonly IEquipoService _service;

        public EquiposController(IEquipoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Equipo>>> GetAll() => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<Equipo>> GetById(int id)
        {
            var equipo = await _service.GetByIdAsync(id);
            if (equipo == null) return NotFound();
            return Ok(equipo);
        }

        [HttpPost]
        public async Task<ActionResult> Create(Equipo equipo)
        {
            await _service.AddAsync(equipo);
            return CreatedAtAction(nameof(GetById), new { id = equipo.Id }, equipo);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Equipo equipo)
        {
            if (id != equipo.Id) return BadRequest();
            await _service.UpdateAsync(equipo);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
    }
}
