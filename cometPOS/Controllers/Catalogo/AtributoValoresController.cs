using cometPOS.Data;
using cometPOS.DTOs.Catalogo;
using cometPOS.Models;
using cometPOS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cometPOS.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AtributoValoresController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AtributoValoresController(AppDbContext context)
        {
            _context = context;
        }

        private int EmpresaId => User.EmpresaId() ?? 0;

        private IQueryable<AtributoValor> AtributoValoresMiEmpresa() =>
            _context.AtributoValores.Where(u => u.Atributo.EmpresaId == EmpresaId);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AtributoValorDto>>> ObtenerAtributoValores() 
        {
            var atributosValores = await AtributoValoresMiEmpresa()
                .Select(u => new AtributoValorDto
                {
                    Id = u.Id,
                    AtributoId = u.AtributoId,
                    AtributoNombre = u.Atributo.Nombre,
                    Valor = u.Valor,
                    Orden = u.Orden
                }).ToListAsync();

            return Ok(atributosValores);
        }

        [HttpPost("Crear")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<AtributoValorDto>> CrearAtributoValor(CrearAtributoValorDto dto) 
        {
            if (!await _context.Atributos.AnyAsync(a => a.Id == dto.AtributoId && a.EmpresaId == EmpresaId))
                return BadRequest("El atributo no existe o no pertenece a tu empresa.");
            if (await _context.AtributoValores.AnyAsync(a => a.AtributoId == dto.AtributoId && a.Valor == dto.Valor && a.Atributo.EmpresaId == EmpresaId))
                return Conflict("Ya existe un valor de atributo con el mismo valor para este atributo.");

            var atributoNombre = await _context.Atributos
                .Where(a => a.Id == dto.AtributoId && a.EmpresaId == EmpresaId)
                .Select(a => a.Nombre)
                .FirstOrDefaultAsync() ?? string.Empty;

            var atributoValor = new AtributoValor
            {
                AtributoId = dto.AtributoId,
                Valor = dto.Valor,
                Orden = dto.Orden
            };
            _context.AtributoValores.Add(atributoValor);
            await _context.SaveChangesAsync();

            var resultado = new AtributoValorDto
            {
                Id = atributoValor.Id,
                AtributoId = atributoValor.AtributoId,
                AtributoNombre = atributoNombre,
                Valor = atributoValor.Valor,
                Orden = atributoValor.Orden
            };
            return CreatedAtAction(nameof(ObtenerAtributoValores), null, resultado);
        }
    }
}
