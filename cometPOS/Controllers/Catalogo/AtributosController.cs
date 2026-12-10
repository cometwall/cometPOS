using cometPOS.Data;
using cometPOS.Models;
using cometPOS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using cometPOS.DTOs.Catalogo;
using Microsoft.EntityFrameworkCore;

namespace cometPOS.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AtributosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AtributosController(AppDbContext context)
        {
            _context = context;
        }

        private int EmpresaId => User.EmpresaId() ?? 0;

        private IQueryable<Atributo> AtributosMiEmpresa() =>
            _context.Atributos.Where(u => u.EmpresaId == EmpresaId);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AtributoDto>>> ObtenerAtributos()
        {
            var atributos = await AtributosMiEmpresa()
                .Where(u => u.Activo)
                .Select(u => new AtributoDto
                {
                    Id = u.Id,
                    Nombre = u.Nombre,
                    Activo = u.Activo
                }).ToListAsync();

            return Ok(atributos);
        }

        [HttpPost("Crear")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<AtributoDto>> CrearAtributo(CrearAtributoDto dto)
        {
            if (await _context.Atributos.AnyAsync(u => u.Nombre == dto.Nombre && u.EmpresaId == EmpresaId))
                return Conflict("Ya existe un atributo con ese nombre.");

            var atributo = new Atributo
            {
                EmpresaId = EmpresaId,
                Nombre = dto.Nombre,
                Activo = true
            };
            _context.Atributos.Add(atributo);
            await _context.SaveChangesAsync();

            var resultado = new AtributoDto
            {
                Id = atributo.Id,
                Nombre = atributo.Nombre,
                Activo = atributo.Activo
            };

            return CreatedAtAction(nameof(ObtenerAtributos), null, resultado);
        }
    }
}
