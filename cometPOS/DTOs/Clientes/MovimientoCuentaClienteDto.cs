namespace cometPOS.DTOs.Clientes
{
    public class MovimientoCuentaClienteDto
    {
        public long Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // "Abono" o "Cargo" 
        public decimal Monto { get; set; }
        public decimal? SaldoResultante { get; set; } // Saldo después de un movimiento
        public string? MetodoPago { get; set; } // "Efectivo", "Tarjeta", "Transferencia", etc.
        public string? ReferenciaTipo { get; set; } // "Venta"
        public long? ReferenciaId { get; set; } // Número de referencia de la transacción
        public string? Notas { get; set; }
        public int? UsuarioId { get; set; }
        public string? UsuarioNombre { get; set; }
    }
}
