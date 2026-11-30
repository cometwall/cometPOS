using System.ComponentModel.DataAnnotations;

namespace cometPOS.DTOs.Catalogo
{
    public class CrearIdentificadorDto
    {
        public int VarianteId { get; set; }
        [Required]
        public string Tipo { get; set; } = "EAN13";
        [Required]
        public string Codigo { get; set; } = string.Empty;
        public int? UnidadId { get; set; }
        public bool EsPrincipal { get; set; } = false;
    }
}
