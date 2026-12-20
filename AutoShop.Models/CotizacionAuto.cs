using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("CotizacionAuto")]
    public class CotizacionAuto
    {
        // Valores permitidos por CK_CotizacionAuto_Estatus
        public const string EstatusPendiente = "Pendiente";
        public const string EstatusAceptada = "Aceptada";
        public const string EstatusRechazada = "Rechazada";
        public const string EstatusVencida = "Vencida";

        [Key]
        public int IdCotizacion { get; set; }

        // DEFAULT GETDATE() en la BD: si no se asigna, la BD pone la fecha actual
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime Fecha { get; set; }

        [Display(Name = "Precio final")]
        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio final no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? PrecioFinal { get; set; }

        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Cliente? Cliente { get; set; }

        [Display(Name = "Automóvil")]
        public int IdAuto { get; set; }

        [ForeignKey(nameof(IdAuto))]
        public Auto? Auto { get; set; }

        [Required(ErrorMessage = "El estatus es obligatorio")]
        [RegularExpression("^(Pendiente|Aceptada|Rechazada|Vencida)$", ErrorMessage = "El estatus debe ser Pendiente, Aceptada, Rechazada o Vencida")]
        [StringLength(20)]
        [Column(TypeName = "varchar(20)")]
        public string Estatus { get; set; } = EstatusPendiente;

        [Display(Name = "Vigente hasta")]
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime? FechaVigencia { get; set; }

        [Display(Name = "Empleado")]
        public int? IdEmpleado { get; set; }

        [ForeignKey(nameof(IdEmpleado))]
        public Empleado? Empleado { get; set; }

        // Relaciones inversas
        public ICollection<DetalleCotizacion> Detalles { get; set; } = new List<DetalleCotizacion>();
        public ICollection<VentaAuto> VentasAuto { get; set; } = new List<VentaAuto>();
    }
}
