using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("Seguro")]
    public class Seguro
    {
        [Key]
        public int IdSeguro { get; set; }

        [Display(Name = "Tipo de seguro")]
        [Required(ErrorMessage = "El tipo de seguro es obligatorio")]
        [StringLength(100, ErrorMessage = "El tipo de seguro no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string TipoSeguro { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "La cobertura no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(200)")]
        public string? Cobertura { get; set; }

        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        [Display(Name = "Aseguradora")]
        public int IdAseguradora { get; set; }

        [ForeignKey(nameof(IdAseguradora))]
        public Aseguradora? Aseguradora { get; set; }

        // Relaciones inversas
        public ICollection<VentaSeguro> Ventas { get; set; } = new List<VentaSeguro>();
    }
}
