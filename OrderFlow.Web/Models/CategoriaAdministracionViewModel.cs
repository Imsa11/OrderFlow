
namespace OrderFlow.Web.Models
{
    public class CategoriaAdministracionViewModel
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public int? CategoriaPadreId { get; set; }

        public string? CategoriaPadreNombre { get; set; }

        public bool Activa { get; set; }

        public DateTime FechaCreacion { get; set; }
    }
}
