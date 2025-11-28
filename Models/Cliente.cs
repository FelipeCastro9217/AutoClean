using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    // SPRINT 3 - Módulo Control de Clientes
    [Table("Cliente")]
    public class Cliente
    {
        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        [Column("nombre")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "El apellido no puede exceder 50 caracteres")]
        [Column("apellido")]
        public string Apellido { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        [StringLength(15, ErrorMessage = "El teléfono no puede exceder 15 caracteres")]
        [Phone(ErrorMessage = "Formato de teléfono inválido")]
        [Column("telefono")]
        public string Telefono { get; set; }

        [Required(ErrorMessage = "El email es obligatorio")]
        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [Column("email")]
        public string Email { get; set; }

        [StringLength(100, ErrorMessage = "La dirección no puede exceder 100 caracteres")]
        [Column("direccion")]
        public string Direccion { get; set; }

        [Column("fecha_registro")]
        [DataType(DataType.Date)]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        // Relaciones
        public virtual ICollection<Vehiculo> Vehiculos { get; set; }
        public virtual ICollection<Turno> Turnos { get; set; }
        public virtual ICollection<NotificacionCliente> Notificaciones { get; set; }
        public virtual ClasificacionCliente Clasificacion { get; set; }

        [NotMapped]
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}