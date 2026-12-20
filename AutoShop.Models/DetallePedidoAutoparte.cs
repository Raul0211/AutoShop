using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("DetallePedidoAutoparte")]
    public class DetallePedidoAutoparte
    {
        [Key]
        public int IdDetallePedido { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Display(Name = "Precio unitario")]
        [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio unitario no puede ser negativo")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Display(Name = "Pedido")]
        public int IdPedido { get; set; }

        [ForeignKey(nameof(IdPedido))]
        public PedidoAutoparte? Pedido { get; set; }

        [Display(Name = "Autoparte")]
        public int IdAutoparte { get; set; }

        [ForeignKey(nameof(IdAutoparte))]
        public Autoparte? Autoparte { get; set; }
    }
}
