using AutoClean.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    // SPRINT 2 - Módulo Registro de Servicios
    [Table("HistorialServicio")]
    public class HistorialServicio
    {
        [Key]
        [Column("id_historial")]
        public int IdHistorial { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [Column("fecha")]
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "La acción es obligatoria")]
        [StringLength(100, ErrorMessage = "La acción no puede exceder 100 caracteres")]
        [Column("accion")]
        public string Accion { get; set; }

        [ForeignKey("Servicio")]
        [Column("id_servicio")]
        public int? IdServicio { get; set; }

        [ForeignKey("Turno")]
        [Column("ctur")]
        public int? CodigoTurno { get; set; }

        [Column("usuario_registro")]
        [StringLength(50)]
        public string UsuarioRegistro { get; set; }

        // Relaciones
        public virtual Servicio Servicio { get; set; }
        public virtual Turno Turno { get; set; }
    }
}