using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoClean.Core.Models
{
    // SPRINT 2 - Módulo Registro de Servicios
    [Table("TipoServicio")]
    public class TipoServicio
    {
        [Key]
        [Column("id_tipo_servicio")]
        public int IdTipoServicio { get; set; }

        [Required(ErrorMessage = "El nombre del tipo es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder 50 caracteres")]
        [Column("nombre")]
        public string Nombre { get; set; }

        [StringLength(150, ErrorMessage = "La descripción no puede exceder 150 caracteres")]
        [Column("descripcion")]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0, 999999.99, ErrorMessage = "El precio debe estar entre 0 y 999999.99")]
        [Column("precio", TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        // Relaciones
        public virtual ICollection<Servicio> Servicios { get; set; }
    }
}