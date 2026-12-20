using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("DetalleCotizacion")]
    public class DetalleCotizacion
    {
        [Key]
        public int IdDetalleCotizacion { get; set; }

        [Required(ErrorMessage = "El concepto es obligatorio")]
        [StringLength(100, ErrorMessage = "El concepto no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string Concepto { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El monto no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }

        [Display(Name = "Cotización")]
        public int IdCotizacion { get; set; }

        [ForeignKey(nameof(IdCotizacion))]
        public CotizacionAuto? Cotizacion { get; set; }
    }
}
