using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    /// <summary>
    /// Cada carro físico del inventario (un Auto es el modelo de catálogo; una UnidadAuto es un vehículo con VIN).
    /// </summary>
    [Table("UnidadAuto")]
    public class UnidadAuto
    {
        // Valores permitidos por CK_UnidadAuto_Estatus
        public const string EstatusDisponible = "Disponible";
        public const string EstatusApartado = "Apartado";
        public const string EstatusVendido = "Vendido";

        [Key]
        public int IdUnidadAuto { get; set; }

        [Display(Name = "Automóvil")]
        public int IdAuto { get; set; }

        [ForeignKey(nameof(IdAuto))]
        public Auto? Auto { get; set; }

        // Único en la BD (UQ_UnidadAuto_VIN) y de exactamente 17 caracteres (CK_UnidadAuto_VIN)
        [Required(ErrorMessage = "El VIN es obligatorio")]
        [StringLength(17, MinimumLength = 17, ErrorMessage = "El VIN debe tener exactamente 17 caracteres")]
        [Column(TypeName = "varchar(17)")]
        public string VIN { get; set; } = string.Empty;

        [StringLength(30, ErrorMessage = "El color no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(30)")]
        public string? Color { get; set; }

        [Required(ErrorMessage = "El estatus es obligatorio")]
        [RegularExpression("^(Disponible|Apartado|Vendido)$", ErrorMessage = "El estatus debe ser Disponible, Apartado o Vendido")]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string Estatus { get; set; } = EstatusDisponible;

        // DEFAULT GETDATE() en la BD: si no se asigna, la BD pone la fecha actual
        [Display(Name = "Fecha de ingreso")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime FechaIngreso { get; set; }

        // Relaciones inversas
        // Una unidad se vende como máximo una vez (UQ_VentaAuto_IdUnidadAuto)
        public VentaAuto? VentaAuto { get; set; }
        public ICollection<VentaSeguro> VentasSeguro { get; set; } = new List<VentaSeguro>();
    }
}
