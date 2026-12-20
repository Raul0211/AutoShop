using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("Empleado")]
    public class Empleado
    {
        [Key]
        public int IdEmpleado { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string Apellido { get; set; } = string.Empty;

        // Único cuando no es NULL (UQ_Empleado_Email, índice filtrado)
        [EmailAddress(ErrorMessage = "El email no tiene un formato válido")]
        [StringLength(150, ErrorMessage = "El email no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(150)")]
        public string? Email { get; set; }

        [Display(Name = "Teléfono")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(20)")]
        public string? Telefono { get; set; }

        [Required(ErrorMessage = "El puesto es obligatorio")]
        [StringLength(50, ErrorMessage = "El puesto no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(50)")]
        public string Puesto { get; set; } = string.Empty;

        [Display(Name = "Fecha de ingreso")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime FechaIngreso { get; set; }

        // DEFAULT 1 en la BD; se inicializa en true para que un empleado nuevo nazca activo
        public bool Activo { get; set; } = true;

        // Relaciones inversas
        public ICollection<CotizacionAuto> Cotizaciones { get; set; } = new List<CotizacionAuto>();
        public ICollection<VentaAuto> VentasAuto { get; set; } = new List<VentaAuto>();
    }
}
