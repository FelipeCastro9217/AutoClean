using AutoClean.Core.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("Servicio")]
    public class Servicio
    {
        [Key]
        [Column("id_servicio")]
        public int IdServicio { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [ForeignKey("Cliente")]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [ForeignKey("Empleado")]
        [Column("id_empleado")]
        public int? IdEmpleado { get; set; }

        [ForeignKey("Vehiculo")]
        [Column("id_vehiculo")]
        public int IdVehiculo { get; set; }

        [ForeignKey("TipoServicio")]
        [Column("id_tipo_servicio")]
        public int IdTipoServicio { get; set; }

        [StringLength(20, ErrorMessage = "El estado no puede exceder 20 caracteres")]
        [Column("estado")]
        public string Estado { get; set; } = "Pendiente"; // Pendiente, En proceso, Finalizado

        // Relaciones
        public virtual Cliente Cliente { get; set; }
        public virtual Empleado Empleado { get; set; }
        public virtual Vehiculo Vehiculo { get; set; }
        public virtual TipoServicio TipoServicio { get; set; }
        public virtual ICollection<Observacion> Observaciones { get; set; }
        public virtual ICollection<Resultado> Resultados { get; set; }
    }
}