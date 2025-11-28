
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("Turno")]
    public class Turno
    {
        [Key]
        [Column("ctur")]
        public int CodigoTurno { get; set; }

        [ForeignKey("Cliente")]
        [Column("ccli")]
        public int CodigoCliente { get; set; }

        [ForeignKey("Empleado")]
        [Column("cemp")]
        public int? CodigoEmpleado { get; set; }

        [ForeignKey("Vehiculo")]
        [Column("id_vehiculo")]
        public int IdVehiculo { get; set; }

        [ForeignKey("Servicio")]
        [Column("cser")]
        public int CodigoServicio { get; set; }

        [Required(ErrorMessage = "La fecha del turno es obligatoria")]
        [Column("ftrn")]
        [DataType(DataType.Date)]
        public DateTime FechaTurno { get; set; }

        [Required(ErrorMessage = "La hora del turno es obligatoria")]
        [StringLength(5, ErrorMessage = "La hora debe tener formato HH:MM")]
        [Column("htrn")]
        public string HoraTurno { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20, ErrorMessage = "El estado no puede exceder 20 caracteres")]
        [Column("estr")]
        public string EstadoTurno { get; set; } = "Pendiente"; // Pendiente, En proceso, Finalizado, Cancelado

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones
        public virtual Cliente Cliente { get; set; }
        public virtual Empleado Empleado { get; set; }
        public virtual Vehiculo Vehiculo { get; set; }
        public virtual Servicio Servicio { get; set; }
        public virtual ICollection<HistorialServicio> HistorialServicios { get; set; }
    }
}