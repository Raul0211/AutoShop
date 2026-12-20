using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("PedidoAutoparte")]
    public class PedidoAutoparte
    {
        [Key]
        public int IdPedido { get; set; }

        // DEFAULT GETDATE() en la BD: si no se asigna, la BD pone la fecha actual
        [DataType(DataType.Date)]
        [Column(TypeName = "date")]
        public DateTime Fecha { get; set; }

        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El total no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal? Total { get; set; }

        [Display(Name = "Cliente")]
        public int IdCliente { get; set; }

        [ForeignKey(nameof(IdCliente))]
        public Cliente? Cliente { get; set; }

        // Relaciones inversas
        public ICollection<DetallePedidoAutoparte> Detalles { get; set; } = new List<DetallePedidoAutoparte>();
    }
}
