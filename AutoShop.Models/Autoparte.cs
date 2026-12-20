using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("Autoparte")]
    public class Autoparte
    {
        [Key]
        public int IdAutoparte { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El tipo es obligatorio")]
        [StringLength(50, ErrorMessage = "El tipo no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(50)")]
        public string Tipo { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Precio { get; set; }

        // DEFAULT 0 en la BD
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        // Relaciones inversas
        public ICollection<DetallePedidoAutoparte> DetallesPedido { get; set; } = new List<DetallePedidoAutoparte>();
    }
}
