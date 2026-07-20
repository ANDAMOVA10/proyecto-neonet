using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_ANDAMOVA_TEC.models
{
    [Table("CLIENTES")]
    public class clientes
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("NOMBRE")]
        [Required]
        public string Nombre { get; set; } = string.Empty;

        [Column("EMAIL")]
        [Required]
        public string Email { get; set; } = string.Empty;
    }
}