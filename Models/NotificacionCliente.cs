
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    [Table("NotificacionCliente")]
public class NotificacionCliente
{
    [Key]
    [Column("id_notificacion")]
    public int IdNotificacion { get; set; }

    [ForeignKey("Cliente")]
    [Column("id_cliente")]
    public int IdCliente { get; set; }

    [Required(ErrorMessage = "El mensaje es obligatorio")]
    [StringLength(200, ErrorMessage = "El mensaje no puede exceder 200 caracteres")]
    [Column("mensaje")]
    public string Mensaje { get; set; }

    [Required(ErrorMessage = "La fecha de envío es obligatoria")]
    [Column("fecha_envio")]
    public DateTime FechaEnvio { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "El estado es obligatorio")]
    [StringLength(20, ErrorMessage = "El estado no puede exceder 20 caracteres")]
    [Column("estado")]
    public string Estado { get; set; } = "Enviada"; // Enviada, Vista, Pendiente

    // Relaciones
    public virtual Cliente Cliente { get; set; }
}
}