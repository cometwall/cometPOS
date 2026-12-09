using System.ComponentModel.DataAnnotations;

namespace cometPOS.DTOs.Clientes
{
    public class RegistrarMovimientosCuentaClienteDto
    {
        [Required]
        public int ClienteId { get; set; }
        public string Tipo { get; set; } = string.Empty; // "Abono" o "Cargo"
        [Required]
        public decimal Monto { get; set; }
        public string? MetodoPago { get; set; } // "Efectivo", "Tarjeta", "Transferencia", etc.
        public string? ReferenciaTipo { get; set; } // "Venta"
        public long? ReferenciaId { get; set; } // Número de referencia de la transacción
        public string? Notas { get; set; }
    }
}
