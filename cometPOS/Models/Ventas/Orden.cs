using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cometPOS.Models
{
    public class Orden
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public Empresa Empresa { get; set; } = null!;
        public int SucursalId { get; set; }
        public Sucursal Sucursal { get; set; } = null!;
        public int? ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        [Required]
        public string Estado { get; set; } = string.Empty; //Abierta, Cerrada o Cancelada
        [Column(TypeName = "numeric(18,4)")]
        public decimal Total { get; set; }
        public string? Notas { get; set; }
        public DateTime FechaApertura { get; set; } = DateTime.UtcNow;
        public DateTime? FechaCierre { get; set; }
        public ICollection<OrdenDetalle> Detalles { get; set; } = new List<OrdenDetalle>();
    }
}
