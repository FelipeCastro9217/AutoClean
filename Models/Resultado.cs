using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("Resultado")]
    public class Resultado
    {
        [Key]
        [Column("id_resultado")]
        public int IdResultado { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria")]
        [StringLength(150, ErrorMessage = "La descripción no puede exceder 150 caracteres")]
        [Column("descripcion")]
        public string Descripcion { get; set; }

        [ForeignKey("Servicio")]
        [Column("id_servicio")]
        public int IdServicio { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones
        public virtual Servicio Servicio { get; set; }
    }
}
