using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("Observacion")]
    public class Observacion
    {
        [Key]
        [Column("id_observacion")]
        public int IdObservacion { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(150, ErrorMessage = "La descripción no puede exceder 150 caracteres")]
        [Column("descripcion")]
        public string Descripcion { get; set; }

        [ForeignKey("Servicio")]
        [Column("id_servicio")]
        public int IdServicio { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        [Column("usuario_registro")]
        [StringLength(50)]
        public string UsuarioRegistro { get; set; }

        // Relaciones
        public virtual Servicio Servicio { get; set; }
    }
}
