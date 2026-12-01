namespace cometPOS.DTOs.Catalogo
{
    public class AtributoValorDto
    {
        public int Id { get; set; }
        public int AtributoId { get; set; }
        public string AtributoNombre { get; set; } = string.Empty;
        public string Valor { get; set; } = string.Empty;
        public int Orden { get; set; }
    }
}
