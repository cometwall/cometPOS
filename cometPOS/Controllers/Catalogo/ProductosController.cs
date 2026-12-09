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
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        private int EmpresaId => User.EmpresaId() ?? 0;

        private IQueryable<Producto> ProductosMiEmpresa() =>
            _context.Productos.Where(p => p.EmpresaId == EmpresaId);

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> ObtenerProductos() 
        {
            var productos = await ProductosMiEmpresa()
                .Where(p => p.Activo)
                .Select(p => new ProductoDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    CategoriaId = p.CategoriaId,
                    MarcaId = p.MarcaId,
                    Sku = p.Variantes
                    .Where(v => v.Activa && v.EsDefault)
                    .Select(v => v.Sku)
                    .FirstOrDefault(),

                    PrecioVenta = p.Variantes
                    .Where(v => v.Activa && v.EsDefault)
                    .Select(v => v.PrecioVenta)
                    .FirstOrDefault()
                })
                .ToListAsync();
            return Ok(productos);
        }

        [HttpGet("{id}/Atributos")]
        public async Task<ActionResult<IEnumerable<ProductoAtributoDto>>> ObtenerAtributosProducto(int id)
        {
            if (!await _context.Productos.AnyAsync(p => p.Id == id && p.EmpresaId == EmpresaId))
                return NotFound("El producto no existe o no pertenece a tu empresa.");

            var atributos = await _context.ProductoAtributos
                .Where(pa => pa.ProductoId == id && pa.Producto.EmpresaId == EmpresaId)
                .Select(pa => new ProductoAtributoDto
                {
                    ProductoId = pa.ProductoId,
                    AtributoId = pa.AtributoId,
                    AtributoNombre = pa.Atributo.Nombre,
                    Orden = pa.Orden
                })
                .ToListAsync();

            return Ok(atributos);
        }

        [HttpPost("{id}/Atributos/Asignar")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<ProductoAtributoDto>> AsignarAtributoProducto(int id, AsignarAtributoDto dto)
        {
            if (!await _context.Productos.AnyAsync(p => p.Id == id && p.EmpresaId == EmpresaId))
                return NotFound("El producto no existe o no pertenece a tu empresa.");
            if (!await _context.Atributos.AnyAsync(a => a.Id == dto.AtributoId && a.EmpresaId == EmpresaId))
                return NotFound("El atributo no existe o no pertenece a tu empresa.");
            if (await _context.ProductoAtributos.AnyAsync(pa => pa.ProductoId == id && pa.AtributoId == dto.AtributoId))
                return Conflict("El atributo ya está asignado al producto.");

            var atributoNombre = await _context.Atributos
                .Where(a => a.Id == dto.AtributoId && a.EmpresaId == EmpresaId)
                .Select(a => a.Nombre)
                .FirstOrDefaultAsync() ?? string.Empty;

            var productoAtributo = new ProductoAtributo
            {
                ProductoId = id,
                AtributoId = dto.AtributoId,
                Orden = dto.Orden
            };
            _context.ProductoAtributos.Add(productoAtributo);
            await _context.SaveChangesAsync();
            var resultado = new ProductoAtributoDto
            {
                ProductoId = productoAtributo.ProductoId,
                AtributoId = productoAtributo.AtributoId,
                AtributoNombre = atributoNombre,
                Orden = productoAtributo.Orden
            };
            return CreatedAtAction(nameof(ObtenerAtributosProducto), new { id = id }, resultado);
        }

        [HttpPost("Crear")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<ProductoCreadoDto>> CrearProducto(CrearProductoDto dto)
        { 
            if (!await _context.UnidadesMedida.AnyAsync(p => p.Id == dto.UnidadBaseId && p.EmpresaId == EmpresaId))
                return BadRequest("La unidad base no existe o no pertenece a tu empresa");

            if (await _context.ProductoVariantes.AnyAsync(p => p.Sku == dto.Sku && p.EmpresaId == EmpresaId))
                return Conflict("Ya existe un producto con ese SKU.");

            if (dto.CategoriaId.HasValue &&
                !await _context.Categorias.AnyAsync(c =>
                    c.Id == dto.CategoriaId &&
                    c.EmpresaId == EmpresaId))
            {
                return BadRequest("La categoría no existe o no pertenece a tu empresa");
            }

            if (dto.MarcaId.HasValue &&
                !await _context.Marcas.AnyAsync(m =>
                    m.Id == dto.MarcaId &&
                    m.EmpresaId == EmpresaId))
            {
                return BadRequest("La marca no existe o no pertenece a tu empresa");
            }

            var producto = new Producto
            {
                EmpresaId = EmpresaId,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CategoriaId = dto.CategoriaId,
                MarcaId = dto.MarcaId,
                UnidadBaseId = dto.UnidadBaseId
            };
            var productoVariante = new ProductoVariante
            {
                EmpresaId = EmpresaId,
                Sku = dto.Sku,
                PrecioVenta = dto.PrecioVenta,
                Activa = true,
                EsDefault = true,
                Producto = producto
            };

            _context.Productos.Add(producto);
            _context.ProductoVariantes.Add(productoVariante);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerProductos), null, new ProductoCreadoDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                CategoriaId = producto.CategoriaId,
                MarcaId = producto.MarcaId,
                VarianteId = productoVariante.Id,
                Sku = productoVariante.Sku,
                PrecioVenta = productoVariante.PrecioVenta
            });
        }

        [HttpGet("{id}/Variantes")]
        public async Task<ActionResult<IEnumerable<VarianteDto>>> ObtenerVariantesProducto(int id)
        {
            var productoExiste = await _context.Productos
                .AnyAsync(p => p.Id == id && p.EmpresaId == EmpresaId);
            if (!productoExiste)
                return NotFound("El producto no existe o no pertenece a tu empresa");

            var variantes = await _context.ProductoVariantes
                .Where(v => v.ProductoId == id)
                .Select(v => new VarianteDto
                {
                    Id = v.Id,
                    ProductoId = v.ProductoId,
                    Sku = v.Sku,
                    Nombre = v.Nombre,
                    PrecioVenta = v.PrecioVenta,
                    Activa = v.Activa,
                    EsDefault = v.EsDefault,
                    Valores = v.Valores
                        .Select(vv => new VarianteValorDto
                        {
                            AtributoId = vv.AtributoId,
                            AtributoNombre = vv.Atributo.Nombre,
                            AtributoValorId = vv.AtributoValorId,
                            Valor = vv.AtributoValor.Valor
                        }).ToList()
                }).ToListAsync();

            return Ok(variantes);
        }

        [HttpPost("{id}/Variantes/Crear")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public async Task<ActionResult<VarianteDto>> CrearVariante(int id, CrearVarianteDto dto)
        {
            var producto = await _context.Productos
                .FirstOrDefaultAsync(p => p.Id == id && p.EmpresaId == EmpresaId);

            if (producto == null)
                return NotFound("El producto no existe o no pertenece a tu empresa");

            var skuExiste = await _context.ProductoVariantes
                .AnyAsync(s => s.Sku == dto.Sku && s.EmpresaId == EmpresaId);

            if (skuExiste)
                return BadRequest("El SKU ya existe para esta empresa");

            var atributosIds = dto.Valores
                .Select(v => v.AtributoId)
                .ToList();

            if (atributosIds.Distinct().Count() != atributosIds.Count)
                return BadRequest("No se puede asignar el mismo atributo mas de una vez a una variante");

            var valoresIds = dto.Valores
                .Select(v => v.AtributoValorId)
                .ToList();

            var atributosValidos = await _context.Atributos
                .Where(a => atributosIds.Contains(a.Id) && a.EmpresaId == EmpresaId)
                .Select(a => a.Id)
                .ToListAsync();

            if (atributosValidos.Count != atributosIds.Distinct().Count())
                return BadRequest("Uno o mas atributos no existen o no pertenecen a tu empresa");

            var atributosAsignados = await _context.ProductoAtributos
                .Where(pa => pa.ProductoId == id)
                .Select(pa => pa.AtributoId)
                .ToListAsync();

            if (atributosIds.Except(atributosAsignados).Any())
                return BadRequest("Hay atributos en valores que no están asignados al producto");

            var valoresBD = await _context.AtributoValores
                .Where(av => valoresIds.Contains(av.Id))
                .Select(av => new
                {
                    av.Id,
                    av.AtributoId,
                    Valor = av.Valor,
                    AtributoNombre = av.Atributo.Nombre
                })
                .ToListAsync();

            foreach (var valor in dto.Valores)
            {
                var valorBD = valoresBD.FirstOrDefault(
                    av => av.Id == valor.AtributoValorId);
                if (valorBD == null)
                    return BadRequest(
                        $"El valor de atributo con ID {valor.AtributoValorId} no existe");
                if (valorBD.AtributoId != valor.AtributoId)
                    return BadRequest(
                        $"El valor de atributo con ID {valor.AtributoValorId} no pertenece al atributo " +
                        $"con ID {valor.AtributoId}");
            }

            var variante = new ProductoVariante
            {
                EmpresaId = EmpresaId,
                ProductoId = id,
                Sku = dto.Sku,
                Nombre = dto.Nombre,
                PrecioVenta = dto.PrecioVenta,
                Activa = true,
                EsDefault = false,
                FechaCreacion = DateTime.UtcNow,

                Valores = dto.Valores.Select(v => new VarianteValor 
                {
                    AtributoId = v.AtributoId,
                    AtributoValorId = v.AtributoValorId
                }).ToList()
            };

            _context.ProductoVariantes.Add(variante);

            await _context.SaveChangesAsync();

            var resultado = new VarianteDto
            {
                Id = variante.Id,
                ProductoId = variante.ProductoId,
                Sku = variante.Sku,
                Nombre = variante.Nombre,
                PrecioVenta = variante.PrecioVenta,
                Activa = variante.Activa,
                EsDefault = variante.EsDefault,
                Valores = variante.Valores.Select(v =>
                {
                    var valorBD = valoresBD.First(av => av.Id == v.AtributoValorId);

                    return new VarianteValorDto
                    {
                        AtributoId = v.AtributoId,
                        AtributoNombre = valorBD.AtributoNombre,
                        AtributoValorId = v.AtributoValorId,
                        Valor = valorBD.Valor
                    };
                }).ToList()
            };
            return CreatedAtAction(nameof(ObtenerVariantesProducto), new { id = variante.ProductoId }, resultado);
        }
    }
}
