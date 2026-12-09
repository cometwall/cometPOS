using System.ComponentModel.DataAnnotations;

namespace cometPOS.DTOs.Clientes
{
    public class CrearClienteDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal LimiteCredito { get; set; } = 0;
        public int? SucursalId { get; set; }
    }
}
