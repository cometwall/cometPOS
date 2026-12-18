using System.ComponentModel.DataAnnotations.Schema;

namespace cometPOS.Models
{
    public class OrdenDetalle
    {
        public int Id { get; set; }
        public int OrdenId { get; set; }
        public Orden Orden { get; set; } = null!;
        public int VarianteId { get; set; }
        public ProductoVariante ProductoVariante { get; set; } = null!;
        public int UnidadId { get; set; }
        public UnidadMedida UnidadMedida { get; set; } = null!;
        [Column(TypeName = "numeric(18,4)")]
        public decimal Cantidad { get; set; }
        [Column(TypeName ="numeric(18,6)")]
        public decimal Factor { get; set; }
        [Column(TypeName ="numeric(18,4)")]
        public decimal PrecioUnitario { get; set; }
        [Column(TypeName = "numeric(18,4)")]
        public decimal Descuento { get; set; } = 0;
        [Column(TypeName = "numeric(18,4)")]
        public decimal Subtotal { get; set; }
        public string? Notas { get; set; }
    }
}