using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_ANDAMOVA_TEC.models
{
    [Table("VENTAS")]
    public class ventas
    {
        [Key]
        [Column("ID")]
        public int Id { get; set; }

        [Column("FECHA")]
        [Required]
        public DateTime Fecha { get; set; }

        [Column("CLIENTE_ID")]
        [Required]
        public int ClienteId { get; set; }
    }
}