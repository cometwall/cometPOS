using System.ComponentModel.DataAnnotations;

namespace cometPOS.DTOs.Catalogo
{
    public class CrearAtributoDto
    {
        [Required]
        public string Nombre { get; set; } = string.Empty;
    }
}
