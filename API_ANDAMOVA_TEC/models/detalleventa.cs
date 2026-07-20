using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_ANDAMOVA_TEC.models
{
    [Table("DETALLES_VENTAS")] 
    public class detalleventa
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("VENTA_ID")]
        [Required]
        public int VentaId { get; set; }

        [Column("PRODUCTO_ID")]
        [Required]
        public int ProductoId { get; set; }

        [Column("CANTIDAD")]
        [Required]
        public int Cantidad { get; set; }

        [Column("PRECIO_UNITARIO")]
        [Required]
        public decimal PrecioUnitario { get; set; }
    }
}