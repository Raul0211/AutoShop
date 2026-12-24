using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("Cliente")]
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(100, ErrorMessage = "El apellido no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string Apellido { get; set; } = string.Empty;

        // Único cuando no es NULL (UQ_Cliente_Email, índice filtrado)
        [EmailAddress(ErrorMessage = "El email no tiene un formato válido")]
        [StringLength(150, ErrorMessage = "El email no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(150)")]
        public string? Email { get; set; }

        [Display(Name = "Teléfono")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(20)")]
        public string? Telefono { get; set; }

        [Display(Name = "Dirección")]
        [StringLength(200, ErrorMessage = "La dirección no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(200)")]
        public string? Direccion { get; set; }

        // 12 caracteres (persona moral) o 13 (persona física); solo validación de la app, no hay CHECK en BD
        [StringLength(13, ErrorMessage = "El RFC no puede exceder {1} caracteres")]
        [RegularExpression(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", ErrorMessage = "El RFC no tiene un formato válido")]
        [Column(TypeName = "varchar(13)")]
        public string? RFC { get; set; }

        // Relaciones inversas
        public ICollection<CotizacionAuto> Cotizaciones { get; set; } = new List<CotizacionAuto>();
        public ICollection<PedidoAutoparte> PedidosAutoparte { get; set; } = new List<PedidoAutoparte>();
        public ICollection<VentaSeguro> VentasSeguro { get; set; } = new List<VentaSeguro>();
        public ICollection<VentaAuto> VentasAuto { get; set; } = new List<VentaAuto>();
    }
}
