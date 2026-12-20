using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("VentaSeguro")]
    public class VentaSeguro
    {
        [Key]
        public int IdVentaSeguro { get; set; }

        // DEFAULT GETDATE() en la BD: si no se asigna, la BD pone la fecha actual
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime Fecha { get; set; }

        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Cliente? Cliente { get; set; }

        [Display(Name = "Seguro")]
        public int IdSeguro { get; set; }

        [ForeignKey(nameof(IdSeguro))]
        public Seguro? Seguro { get; set; }

        // Se conserva por ahora; a futuro el seguro se liga a la unidad física (IdUnidadAuto)
        [Display(Name = "Automóvil")]
        public int IdAuto { get; set; }

        [ForeignKey(nameof(IdAuto))]
        public Auto? Auto { get; set; }

        [Display(Name = "Unidad")]
        public int? IdUnidadAuto { get; set; }

        [ForeignKey(nameof(IdUnidadAuto))]
        public UnidadAuto? UnidadAuto { get; set; }

        [Display(Name = "Número de póliza")]
        [StringLength(50, ErrorMessage = "El número de póliza no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(50)")]
        public string? NumeroPoliza { get; set; }

        // CK_VentaSeguro_Fechas en la BD: FechaFin > FechaInicio
        [Display(Name = "Inicio de vigencia")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime? FechaInicio { get; set; }

        [Display(Name = "Fin de vigencia")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime? FechaFin { get; set; }

        [Display(Name = "Precio pagado")]
        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio pagado no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? PrecioPagado { get; set; }
    }
}
