
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("Vehiculo")]
    public class Vehiculo
    {
        [Key]
        [Column("id_vehiculo")]
        public int IdVehiculo { get; set; }

        [Required(ErrorMessage = "La placa es obligatoria")]
        [StringLength(10, ErrorMessage = "La placa no puede exceder 10 caracteres")]
        [Column("placa")]
        public string Placa { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria")]
        [StringLength(50, ErrorMessage = "La marca no puede exceder 50 caracteres")]
        [Column("marca")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "El modelo es obligatorio")]
        [StringLength(50, ErrorMessage = "El modelo no puede exceder 50 caracteres")]
        [Column("modelo")]
        public string Modelo { get; set; }

        [StringLength(30, ErrorMessage = "El color no puede exceder 30 caracteres")]
        [Column("color")]
        public string Color { get; set; }

        [Required(ErrorMessage = "El tipo es obligatorio")]
        [StringLength(30, ErrorMessage = "El tipo no puede exceder 30 caracteres")]
        [Column("tipo")]
        public string Tipo { get; set; } // carro, moto, camioneta

        [ForeignKey("Cliente")]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        // Relaciones
        public virtual Cliente Cliente { get; set; }
        public virtual ICollection<Turno> Turnos { get; set; }
    }
}