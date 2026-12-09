namespace cometPOS.DTOs.Clientes
{
    public class ClienteDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }
        public decimal Saldo { get; set; }
        public string? Email { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
        public decimal LimiteCredito { get; set; }
        public int SucursalId { get; set; }
    }
}
