using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("Auto")]
    public class Auto
    {
        [Key]
        public int IdAuto { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria")]
        [StringLength(50, ErrorMessage = "La marca no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(50)")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "El modelo es obligatorio")]
        [StringLength(50, ErrorMessage = "El modelo no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(50)")]
        public string Modelo { get; set; } = string.Empty;

        // CK_Auto_Anio en la BD: entre 1990 y el año actual + 1 (el límite superior exacto lo valida la BD)
        [Display(Name = "Año")]
        [Range(1990, 2100, ErrorMessage = "El año debe ser 1990 o posterior")]
        public int Anio { get; set; }

        [Display(Name = "Precio base")]
        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio base no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioBase { get; set; }

        // FK a TipoAuto.IdTipoAuto (FK_Auto_TipoAuto_Tipo)
        [Display(Name = "Tipo")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tipo de auto")]
        public int Tipo { get; set; }

        [ForeignKey(nameof(Tipo))]
        public TipoAuto? TipoAuto { get; set; }

        // DEFAULT 0 en la BD
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        // Relaciones inversas
        public ICollection<UnidadAuto> Unidades { get; set; } = new List<UnidadAuto>();
        public ICollection<CotizacionAuto> Cotizaciones { get; set; } = new List<CotizacionAuto>();
        public ICollection<VentaSeguro> VentasSeguro { get; set; } = new List<VentaSeguro>();
    }
}
