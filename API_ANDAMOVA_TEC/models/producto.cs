using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_ANDAMOVA_TEC.models
{
    [Table("PRODUCTOS")] 
    public class producto 
    {
        [Key] 
        [Column("ID")]
        public int Id { get; set; }

        [Column("NOMBRE")]
        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Column("PRECIO")]
        [Required]
        public decimal Precio { get; set; }

        [Column("STOCK")]
        [Required]
        public int Stock { get; set; }
    }
}