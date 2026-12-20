using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("VentaAuto")]
    public class VentaAuto
    {
        [Key]
        public int IdVentaAuto { get; set; }

        // datetime con DEFAULT GETDATE() en la BD: si no se asigna, la BD pone la fecha y hora actual
        [Column(TypeName = "datetime")]
        public DateTime Fecha { get; set; }

        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Cliente? Cliente { get; set; }

        // Único en la BD: una unidad solo se vende una vez
        [Display(Name = "Unidad")]
        public int IdUnidadAuto { get; set; }

        [ForeignKey(nameof(IdUnidadAuto))]
        public UnidadAuto? UnidadAuto { get; set; }

        [Display(Name = "Empleado")]
        public int IdEmpleado { get; set; }

        [ForeignKey(nameof(IdEmpleado))]
        public Empleado? Empleado { get; set; }

        [Display(Name = "Cotización")]
        public int? IdCotizacion { get; set; }

        [ForeignKey(nameof(IdCotizacion))]
        public CotizacionAuto? Cotizacion { get; set; }

        [Display(Name = "Precio final")]
        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio final no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioFinal { get; set; }

        [Display(Name = "Forma de pago")]
        [Required(ErrorMessage = "La forma de pago es obligatoria")]
        [StringLength(30, ErrorMessage = "La forma de pago no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(30)")]
        public string FormaPago { get; set; } = string.Empty;
    }
}
