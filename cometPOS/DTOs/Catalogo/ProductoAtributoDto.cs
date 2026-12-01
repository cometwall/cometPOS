namespace cometPOS.DTOs.Catalogo
{
    public class ProductoAtributoDto
    {
        public int ProductoId { get; set; }
        public int AtributoId { get; set; }
        public string AtributoNombre { get; set; } = string.Empty;
        public int Orden { get; set; }
    }
}
