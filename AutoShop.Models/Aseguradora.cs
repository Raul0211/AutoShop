using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AutoShop.Models
{
    [Table("Aseguradora")]
    public class Aseguradora
    {
        [Key]
        public int IdAseguradora { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(100)")]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Teléfono")]
        [StringLength(20, ErrorMessage = "El teléfono no puede exceder {1} caracteres")]
        [Column(TypeName = "varchar(20)")]
        public string? Telefono { get; set; }

        // Esto es porque Aseguradora tiene una relación uno a muchos con Seguro, es decir, una aseguradora puede tener muchos seguros asociados.
        // Asi mismo Aseguradora y Seguro tienen relacion
        public ICollection<Seguro> Seguros { get; set; } = new List<Seguro>();
    }
}
