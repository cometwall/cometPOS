using System.ComponentModel.DataAnnotations;

namespace cometPOS.DTOs.Catalogo
{
    public class CrearAtributoValorDto
    {
        public int AtributoId { get; set; }
        [Required]
        public string Valor { get; set; } = string.Empty;
        public int Orden { get; set; }
    }
}
