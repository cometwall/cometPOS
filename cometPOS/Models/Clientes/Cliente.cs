using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cometPOS.Models
{
    public class Cliente
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;
        public int SucursalId { get; set; }
        public Sucursal Sucursal { get; set; } = null!;
        [Required]
        public string Nombre { get; set; } = string.Empty;
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        [Column(TypeName = "numeric(18,4)")]
        public decimal LimiteCredito { get; set; } = 0;
        [Column(TypeName = "numeric(18,4)")]
        public decimal Saldo { get; set; } = 0;
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaActualizacion { get; set; }
    }
}
