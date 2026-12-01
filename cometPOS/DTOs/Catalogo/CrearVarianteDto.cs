using System.ComponentModel.DataAnnotations;

namespace cometPOS.DTOs.Catalogo
{
    public class CrearVarianteDto
    {
        [Required]
        public string Sku { get; set; } = string.Empty;
        public string? Nombre { get; set; }
        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal PrecioVenta { get; set; } = 0;
        [Required]
        [MinLength(1)]
        public List<VarianteValorInputDto> Valores { get; set; } = new();
    }
}
