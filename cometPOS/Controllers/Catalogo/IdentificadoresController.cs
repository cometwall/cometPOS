using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using cometPOS.Models;
using Microsoft.EntityFrameworkCore;
using cometPOS.Data;
using cometPOS.DTOs.Catalogo;
using cometPOS.Services;

namespace cometPOS.Controllers.Catalogo
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IdentificadoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public IdentificadoresController(AppDbContext context) 
        {
            _context = context;
        }

        private int EmpresaId => User.EmpresaId() ?? 0;

        private IQueryable<IdentificadorProducto> IdentificadorMiEmpresa() =>
            _context.IdentificadoresProducto.Where(p => p.EmpresaId == EmpresaId);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IdentificadorDto>>> ObtenerIdentificadores()
        {
            var identificadores = await IdentificadorMiEmpresa()
                .Where(p => p.Activo)
                .Select(p => new IdentificadorDto
                {
                    Id = p.Id,
                    EmpresaId = p.EmpresaId,
                    VarianteId = p.VarianteId,
                    Tipo = p.Tipo,
                    Codigo = p.Codigo,
                    UnidadId = p.UnidadId ?? 0,
                    EsPrincipal = p.EsPrincipal,
                    Activo = p.Activo,
                    FechaCreacion = p.FechaCreacion
                })
                .ToListAsync();

            return Ok(identificadores);
        }

        [HttpPost("Crear")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<IdentificadorDto>> CrearIdentificador(CrearIdentificadorDto dto)
        {
            if (!await _context.ProductoVariantes.AnyAsync(p => p.Id == dto.VarianteId && p.EmpresaId == EmpresaId))
                return BadRequest("La variante no existe o no pertenece a tu empresa");
            if (dto.UnidadId.HasValue && !await _context.UnidadesMedida.AnyAsync(p => p.Id == dto.UnidadId.Value && p.EmpresaId == EmpresaId))
                return BadRequest("La unidad de medida no existe o no pertenece a tu empresa");
            if (await _context.IdentificadoresProducto.AnyAsync(p => p.Codigo == dto.Codigo && p.EmpresaId == EmpresaId))
                return Conflict("El código ya existe para tu empresa");
            if (dto.EsPrincipal && await _context.IdentificadoresProducto.AnyAsync(p => p.VarianteId == dto.VarianteId && p.EsPrincipal && p.EmpresaId == EmpresaId))
                return Conflict("Ya existe un identificador principal para esta variante");
            var identificador = new IdentificadorProducto
            {
                EmpresaId = EmpresaId,
                VarianteId = dto.VarianteId,
                Tipo = dto.Tipo,
                Codigo = dto.Codigo,
                UnidadId = dto.UnidadId,
                EsPrincipal = dto.EsPrincipal
            };
            _context.IdentificadoresProducto.Add(identificador);
            await _context.SaveChangesAsync();
            var identificadorDto = new IdentificadorDto
            {
                Id = identificador.Id,
                EmpresaId = identificador.EmpresaId,
                VarianteId = identificador.VarianteId,
                Tipo = identificador.Tipo,
                Codigo = identificador.Codigo,
                UnidadId = identificador.UnidadId ?? 0,
                EsPrincipal = identificador.EsPrincipal,
                Activo = identificador.Activo,
                FechaCreacion = identificador.FechaCreacion
            };
            return CreatedAtAction(nameof(ObtenerIdentificadores), null, identificadorDto);
        }
    }
}
