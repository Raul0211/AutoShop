using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("TipoAuto")]
    public class TipoAuto
    {
        [Key]
        public int IdTipoAuto { get; set; }

        // Único en la BD (UQ_TipoAuto_Nombre)
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(50)")]
        public string Nombre { get; set; } = string.Empty;

        // Relaciones inversas
        public ICollection<Auto> Autos { get; set; } = new List<Auto>();
    }
}
