using cometPOS.Data;
using cometPOS.DTOs.Clientes;
using cometPOS.Models;
using cometPOS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace cometPOS.Controllers.Clientes
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClientesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private const decimal LimiteCreditoMaximoCajero = 500;
        public ClientesController(AppDbContext context)
        {
            _context = context;
        }

        private int EmpresaId => User.EmpresaId() ?? 0;

        private IQueryable<Cliente> ClienteMiEmpresa() =>
            _context.Clientes.Where(c => c.EmpresaId == EmpresaId);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteDto>>> ObtenerListaClientes() 
        {
            var clientes = await ClienteMiEmpresa()
                .Where(c => c.Activo)
                .Select(c => new ClienteDto 
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    TipoDocumento = c.TipoDocumento,
                    NumeroDocumento = c.NumeroDocumento,
                    Saldo = c.Saldo,
                    Email = c.Email,
                    Telefono = c.Telefono,
                    Direccion = c.Direccion,
                }).ToListAsync();
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteDto>> ObtenerCliente(int id)
        {
            var cliente = await ClienteMiEmpresa()
                .Where(c => c.Activo && c.Id == id)
                .Select(c => new ClienteDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    TipoDocumento = c.TipoDocumento,
                    NumeroDocumento = c.NumeroDocumento,
                    Saldo = c.Saldo,
                    Email = c.Email,
                    Telefono = c.Telefono,
                    Direccion = c.Direccion,
                }).FirstOrDefaultAsync();
            if (cliente == null)
            {
                return NotFound("Cliente no encontrado");
            }

            return Ok(cliente);
        }

        [HttpPost("Crear")]
        [Authorize(Roles = "SuperAdmin,Admin,Cajero")]
        public async Task<ActionResult<ClienteDto>> CrearCliente(CrearClienteDto dto) 
        {
            if( dto.NumeroDocumento != null && await ClienteMiEmpresa().AnyAsync(c => c.NumeroDocumento == dto.NumeroDocumento))
            {
                return BadRequest("Ya existe un cliente con el mismo número de documento");
            }

            if (User.EsCajero() && dto.LimiteCredito > LimiteCreditoMaximoCajero)
            {
                return BadRequest($"No puedes establecer un credito mayor a {LimiteCreditoMaximoCajero}");
            }

            var cliente = new Cliente
            {
                EmpresaId = EmpresaId,
                Nombre = dto.Nombre,
                TipoDocumento = dto.TipoDocumento,
                NumeroDocumento = dto.NumeroDocumento,
                Email = dto.Email,
                Telefono = dto.Telefono,
                Direccion = dto.Direccion,
                LimiteCredito = dto.LimiteCredito
            };

            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            var resultadoDto = new ClienteDto
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                TipoDocumento = cliente.TipoDocumento,
                NumeroDocumento = cliente.NumeroDocumento,
                Saldo = cliente.Saldo,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };

            return StatusCode(StatusCodes.Status201Created, resultadoDto);
        }

        [HttpPut("Actualizar/{id}")]
        [Authorize(Roles = "SuperAdmin,Admin,Cajero")]
        public async Task<ActionResult<ClienteDto>> ActualizarCliente(int id, ActualizarClienteDto dto)
        {
            var cliente = await ClienteMiEmpresa()
                .FirstOrDefaultAsync(c => c.Id == id && c.Activo);

            var puedeEditarCredito = User.IsInRole("Admin") || User.IsInRole("SuperAdmin");

            if (cliente == null)
            {
                return NotFound("Cliente no encontrado");
            }

            if (dto.NumeroDocumento != null &&
                await ClienteMiEmpresa().AnyAsync(c =>
                    c.NumeroDocumento == dto.NumeroDocumento &&
                    c.Id != id))
            {
                return BadRequest("Ya existe un cliente con el mismo número de documento");
            }

            cliente.Nombre = dto.Nombre;
            cliente.TipoDocumento = dto.TipoDocumento;
            cliente.NumeroDocumento = dto.NumeroDocumento;
            cliente.Email = dto.Email;
            cliente.Telefono = dto.Telefono;
            cliente.Direccion = dto.Direccion;
            cliente.FechaActualizacion = DateTime.UtcNow;

            if (dto.LimiteCredito.HasValue && dto.LimiteCredito != cliente.LimiteCredito) 
            {
                if (!puedeEditarCredito)
                    return Forbid();
                cliente.LimiteCredito = dto.LimiteCredito.Value;
            }

            await _context.SaveChangesAsync();

            var resultadoDto = new ClienteDto
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                TipoDocumento = cliente.TipoDocumento,
                NumeroDocumento = cliente.NumeroDocumento,
                Saldo = cliente.Saldo,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion
            };

            return Ok(resultadoDto);
        }
    }
}
