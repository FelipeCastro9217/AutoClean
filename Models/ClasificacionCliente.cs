
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("ClasificacionCliente")]
    public class ClasificacionCliente
    {
        [Key]
        [Column("id_clasificacion")]
        public int IdClasificacion { get; set; }

        [ForeignKey("Cliente")]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        [StringLength(30, ErrorMessage = "La categoría no puede exceder 30 caracteres")]
        [Column("categoria")]
        public string Categoria { get; set; } // Frecuente, Nuevo, VIP, Esporádico

        [Required(ErrorMessage = "La fecha de asignación es obligatoria")]
        [Column("fecha_asignacion")]
        [DataType(DataType.Date)]
        public DateTime FechaAsignacion { get; set; } = DateTime.Now;

        [StringLength(150, ErrorMessage = "El motivo no puede exceder 150 caracteres")]
        [Column("motivo")]
        public string Motivo { get; set; }

        // Relaciones
        public virtual Cliente Cliente { get; set; }
    }
}