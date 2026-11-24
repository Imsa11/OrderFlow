
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderFlow.API.Models
{
    [Table("categorias")]
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public int? CategoriaPadreId { get; set; }

        [ForeignKey(nameof(CategoriaPadreId))]
        public Categoria? CategoriaPadre { get; set; }

        public ICollection<Categoria> Subcategorias { get; set; } = new List<Categoria>();

        public bool Activa { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    }
}
