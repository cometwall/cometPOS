using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cometPOS.Models
{
    public class MovimientoCuentaCliente
    {
        public long Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        [Required]
        public string Tipo { get; set; } = string.Empty; // "Abono" o "Cargo"
        [Column(TypeName = "numeric(18,4)")]
        public decimal Monto { get; set; }
        public string? MetodoPago { get; set; } // "Efectivo", "Tarjeta", "Transferencia", etc.
        public string? ReferenciaTipo { get; set; } // "Venta"
        public long? ReferenciaId { get; set; } // Número de referencia de la transacción
        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public string? Notas { get; set; }
        public DateTime FechaMovimiento { get; set; } = DateTime.UtcNow;
    }
}
