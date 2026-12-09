using cometPOS.Data;
using cometPOS.DTOs;
using cometPOS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using cometPOS.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using cometPOS.DTOs.Clientes;


namespace cometPOS.Controllers.Clientes
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MovimientosCuentaClienteController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MovimientosCuentaClienteController(AppDbContext context)
        {
            _context = context;
        }

        private int EmpresaId => User.EmpresaId() ?? 0;

        private int? UsuarioId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

        private IQueryable<MovimientoCuentaCliente> MovimientosDeMiEmpresa() =>
            _context.MovimientoCuentaClientes
                .Where(m => m.Cliente.EmpresaId == EmpresaId);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovimientoCuentaClienteDto>>> ObtenerMovimientos()
        {
            var movimientos = await MovimientosDeMiEmpresa()
                .Select(m => new MovimientoCuentaClienteDto 
                {
                    Id = m.Id,
                    ClienteId = m.ClienteId,
                    ClienteNombre = m.Cliente.Nombre,
                    Tipo = m.Tipo,
                    Monto = m.Monto,
                    MetodoPago = m.MetodoPago,
                    ReferenciaTipo = m.ReferenciaTipo,
                    ReferenciaId = m.ReferenciaId,
                    Notas = m.Notas,
                    UsuarioId = m.UsuarioId,
                    UsuarioNombre = m.Usuario != null ? m.Usuario.Nombre : null
                }).ToListAsync();
            return Ok(movimientos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovimientoCuentaClienteDto>> ObtenerMovimiento(long id)
        {
            var movimiento = await MovimientosDeMiEmpresa()
                .Where(m => m.Id == id)
                .Select(m => new MovimientoCuentaClienteDto
                {
                    Id = m.Id,
                    ClienteId = m.ClienteId,
                    ClienteNombre = m.Cliente.Nombre,
                    Tipo = m.Tipo,
                    Monto = m.Monto,
                    MetodoPago = m.MetodoPago,
                    ReferenciaTipo = m.ReferenciaTipo,
                    ReferenciaId = m.ReferenciaId,
                    Notas = m.Notas,
                    UsuarioId = m.UsuarioId,
                    UsuarioNombre = m.Usuario != null ? m.Usuario.Nombre : null
                }).FirstOrDefaultAsync();
            if (movimiento == null)
            {
                return NotFound();
            }
            return Ok(movimiento);
        }

        [HttpPost("Registrar")]
        [Authorize(Roles = "SuperAdmin,Admin,Cajero")]
        public async Task<ActionResult<MovimientoCuentaClienteDto>> RegistrarMovimiento(RegistrarMovimientosCuentaClienteDto dto)
        {
            if ( dto.Tipo != "Abono" && dto.Tipo != "Cargo")
            {
                return BadRequest("Tipo de movimiento inválido. Debe ser 'Abono' o 'Cargo'.");
            }
            if (dto.Monto <= 0)
            {
                return BadRequest("El monto debe ser mayor a cero.");
            }
            var cliente = await _context.Clientes
                .FirstOrDefaultAsync(c =>
                c.Id == dto.ClienteId && c.EmpresaId == EmpresaId);

            if (cliente == null)
            {
                return NotFound("Cliente no encontrado o no pertenece a tu empresa.");
            }
            var excedeLimiteCargo = dto.Tipo == "Cargo" && (cliente.Saldo + dto.Monto) > cliente.LimiteCredito;

            var excedeLimiteAbono = dto.Tipo == "Abono" && (cliente.Saldo - dto.Monto) < 0;

            if (excedeLimiteCargo || excedeLimiteAbono)
            {
                return BadRequest("El movimiento excede los límites permitidos.");
            }

            cliente.Saldo = dto.Tipo == "Abono" ? cliente.Saldo - dto.Monto : cliente.Saldo + dto.Monto;

            cliente.FechaActualizacion = DateTime.UtcNow;

            var movimiento = new MovimientoCuentaCliente
            {
                ClienteId = dto.ClienteId,
                Tipo = dto.Tipo,
                Monto = dto.Monto,
                MetodoPago = dto.MetodoPago,
                ReferenciaTipo = dto.ReferenciaTipo,
                ReferenciaId = dto.ReferenciaId,
                UsuarioId = UsuarioId,
                Notas = dto.Notas,
            };

            _context.MovimientoCuentaClientes.Add(movimiento);

            await _context.SaveChangesAsync();

            var respuesta = new MovimientoCuentaClienteDto
            {
                Id = movimiento.Id,
                ClienteId = movimiento.ClienteId,
                ClienteNombre = cliente.Nombre,
                Tipo = movimiento.Tipo,
                Monto = movimiento.Monto,
                SaldoResultante = cliente.Saldo,
                MetodoPago = movimiento.MetodoPago,
                ReferenciaTipo = movimiento.ReferenciaTipo,
                ReferenciaId = movimiento.ReferenciaId,
                UsuarioId = movimiento.UsuarioId,
                Notas = movimiento.Notas
            };

            return CreatedAtAction(nameof(ObtenerMovimiento), new { id = movimiento.Id}, respuesta);
        }
    }
}
