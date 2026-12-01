namespace cometPOS.DTOs.Catalogo
{
    public class VarianteDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string? Nombre { get; set; }
        public decimal PrecioVenta { get; set; }
        public bool Activa { get; set; }
        public bool EsDefault { get; set; }
        public List<VarianteValorDto> Valores { get; set; } = new();
    }
}
