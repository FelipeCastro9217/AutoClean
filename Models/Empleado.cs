using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("Empleado")]
    public class Empleado
    {
        [Key]
        [Column("cemp")]
        public int CodigoEmpleado { get; set; }

        [Required(ErrorMessage = "El nombre del empleado es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        [Column("nomp")]
        public string NombreEmpleado { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio")]
        [StringLength(30, ErrorMessage = "El rol no puede exceder 30 caracteres")]
        [Column("remp")]
        public string RolEmpleado { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [Column("tele")]
        public long TelefonoEmpleado { get; set; }

        [Required(ErrorMessage = "La disponibilidad es obligatoria")]
        [StringLength(20, ErrorMessage = "La disponibilidad no puede exceder 20 caracteres")]
        [Column("disp")]
        public string Disponibilidad { get; set; } = "Disponible"; // Disponible / Ocupado

        // Relaciones
        public virtual ICollection<Turno> TurnosAsignados { get; set; }
    }
}