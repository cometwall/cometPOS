namespace cometPOS.DTOs.Catalogo
{
    public class IdentificadorDto
    {
        public int Id { get; set; }
        public int EmpresaId { get; set; }
        public int VarianteId { get; set; }
        public string Tipo { get; set; } = "EAN13";
        public string Codigo { get; set; } = string.Empty;
        public int? UnidadId { get; set; }
        public bool EsPrincipal { get; set; } = false;
        public bool Activo { get; set; } = true;
        public DateTime FechaCreacion { get; set; }
    }
}
