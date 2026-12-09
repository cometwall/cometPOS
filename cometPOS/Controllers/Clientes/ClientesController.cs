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

        private IQueryable<Cliente> ClienteMiEmpresa()
        {
            var query = _context.Clientes.Where(c => c.EmpresaId == EmpresaId);

            if (!User.EsSuperAdmin() && !User.EsAdmin())
            {
                query = query.Where(c => c.SucursalId == User.SucursalId());
            }
            return query;
        }

        private IQueryable<Cliente> ClientesDeMiEmpresa()
        {
            return _context.Clientes
                .Where(c => c.EmpresaId == EmpresaId);
        }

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
                    LimiteCredito = c.LimiteCredito,
                    SucursalId = c.SucursalId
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
                    LimiteCredito = c.LimiteCredito,
                    SucursalId = c.SucursalId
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
            int sucursalDestino;

            if (User.EsAdmin() || User.EsSuperAdmin())
            {
                sucursalDestino = dto.SucursalId ?? 0;
                if (sucursalDestino == 0)
                {
                    return BadRequest("Se debe especificar una sucursal para el cliente");
                }
                var sucursalValida = await _context.Sucursales
                    .AnyAsync(s => s.Id == sucursalDestino &&
                                   s.EmpresaId == EmpresaId);

                if (!sucursalValida)
                {
                    return BadRequest("La sucursal especificada no es válida para la empresa del usuario");
                }
            }
            else
            {
                sucursalDestino = User.SucursalId() ?? 0;

                if (sucursalDestino == 0)
                {
                    return BadRequest("No se pudo determinar la sucursal del usuario. Por favor, contacte al administrador.");
                }
            }

            if ( dto.NumeroDocumento != null && await ClientesDeMiEmpresa().AnyAsync(c => c.NumeroDocumento == dto.NumeroDocumento))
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
                SucursalId = sucursalDestino,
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
                SucursalId = cliente.SucursalId,
                Nombre = cliente.Nombre,
                TipoDocumento = cliente.TipoDocumento,
                NumeroDocumento = cliente.NumeroDocumento,
                Saldo = cliente.Saldo,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion,
                LimiteCredito = cliente.LimiteCredito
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

            if (!puedeEditarCredito && cliente.SucursalId != User.SucursalId())
            {
                return Forbid();
            }

            if (dto.NumeroDocumento != null &&
                await ClientesDeMiEmpresa().AnyAsync(c =>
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
                SucursalId = cliente.SucursalId,
                NumeroDocumento = cliente.NumeroDocumento,
                Saldo = cliente.Saldo,
                Email = cliente.Email,
                Telefono = cliente.Telefono,
                Direccion = cliente.Direccion,
                LimiteCredito = cliente.LimiteCredito,
            };

            return Ok(resultadoDto);
        }
    }
}
